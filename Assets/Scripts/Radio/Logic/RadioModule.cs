using System;
using System.Collections.Generic;
using System.Text;

namespace UnderPressure.Radio.Logic
{
    /// <summary>States of the radio and sonar module. MAIN_GDD › Radyo ve sonar.</summary>
    public enum RadioModuleState : byte
    {
        /// <summary>The sonar is locked and the radio hears only static.</summary>
        Locked = 0,

        /// <summary>Both knobs and the pressed direction match the target: the radio sends the word in Morse.</summary>
        Signal = 1,

        /// <summary>The right word was typed: the sonar is open and the change timer runs.</summary>
        Unlocked = 2,
    }

    public enum SubmitResult : byte
    {
        Ignored = 0,
        Accepted = 1,
        Rejected = 2,
    }

    [Serializable]
    public struct RadioModuleSettings
    {
        public RadioRanges ranges;
        public string[] words;

        /// <summary>Seconds the sonar stays open before the American system changes (the timer runs only while open).</summary>
        public float openSeconds;

        public int maxCodeLength;
    }

    /// <summary>
    /// Server-side rules of the radio and sonar module, free of Unity so they can be unit tested.
    /// </summary>
    /// <remarks>
    /// Transition table (any input not listed leaves the state as it is):
    /// <code>
    /// Locked   | knobs + direction match the target       | Signal
    /// Signal   | a knob or the direction no longer matches | Locked
    /// Locked   | Submit with the right word                | Unlocked
    /// Signal   | Submit with the right word                | Unlocked
    /// Locked   | Submit with a wrong word                  | Locked   (Rejected, typed text cleared)
    /// Signal   | Submit with a wrong word                  | Signal   (Rejected, typed text cleared)
    /// Unlocked | open timer runs out                       | Locked   (new target and word, direction released, text cleared)
    /// Unlocked | knob, direction or typing                 | Unlocked (knobs move, nothing else)
    /// </code>
    /// The open timer only counts down in Unlocked (user decision: no time passes while the sonar is closed).
    /// </remarks>
    public sealed class RadioModule
    {
        readonly RadioModuleSettings settings;
        readonly Random rng;
        readonly WordRotation words;
        readonly StringBuilder typed = new StringBuilder();

        public RadioModuleState State { get; private set; }
        public RadioTarget Target { get; private set; }
        public string Word => words.Current;
        public int Left { get; private set; }
        public int Right { get; private set; }
        public RadioDirection Pressed { get; private set; }
        public string Typed => typed.ToString();

        /// <summary>Seconds left before the system changes; full while the sonar is closed.</summary>
        public float OpenSecondsLeft { get; private set; }

        /// <summary>Counts system changes (0 for the first system).</summary>
        public int SystemIndex { get; private set; }

        public RadioModuleSettings Settings => settings;
        public IReadOnlyList<string> WordList => words.Words;

        public RadioModule(RadioModuleSettings settings, Random rng)
        {
            this.rng = rng ?? throw new ArgumentNullException(nameof(rng));
            if (settings.maxCodeLength <= 0)
                settings.maxCodeLength = 8;
            if (settings.openSeconds <= 0f)
                settings.openSeconds = 240f;
            this.settings = settings;
            words = new WordRotation(settings.words, rng);
            Target = RadioTarget.Random(rng, settings.ranges, null);
            Left = (settings.ranges.wholeMin + settings.ranges.wholeMax) / 2;
            Right = (settings.ranges.fracMin + settings.ranges.fracMax) / 2;
            // Never start already tuned.
            if (Target.FrequencyMatches(Left, Right))
                Target = new RadioTarget(settings.ranges.ClampWhole(Target.Whole + settings.ranges.minWholeChange),
                    Target.Frac, Target.Direction);
            OpenSecondsLeft = settings.openSeconds;
            State = RadioModuleState.Locked;
        }

        public bool SetLeft(int value)
        {
            int v = settings.ranges.ClampWhole(value);
            if (v == Left)
                return false;
            Left = v;
            Reevaluate();
            return true;
        }

        public bool SetRight(int value)
        {
            int v = settings.ranges.ClampFrac(value);
            if (v == Right)
                return false;
            Right = v;
            Reevaluate();
            return true;
        }

        public void PressDirection(RadioDirection d)
        {
            if (d == RadioDirection.None || (int)d > 4)
                return;
            Pressed = d;
            Reevaluate();
        }

        public bool TypeLetter(char c)
        {
            if (State == RadioModuleState.Unlocked)
                return false;
            c = char.ToUpperInvariant(c);
            if (c < 'A' || c > 'Z' || typed.Length >= settings.maxCodeLength)
                return false;
            typed.Append(c);
            return true;
        }

        public bool Backspace()
        {
            if (State == RadioModuleState.Unlocked || typed.Length == 0)
                return false;
            typed.Length--;
            return true;
        }

        public SubmitResult Submit()
        {
            if (State == RadioModuleState.Unlocked || typed.Length == 0)
                return SubmitResult.Ignored;
            bool ok = typed.ToString() == Word;
            typed.Clear();
            if (!ok)
                return SubmitResult.Rejected;
            State = RadioModuleState.Unlocked;
            OpenSecondsLeft = settings.openSeconds;
            return SubmitResult.Accepted;
        }

        /// <summary>
        /// Advances the open timer. Returns true when the system changed this tick.
        /// </summary>
        /// <param name="deltaSeconds">Seconds since the last tick; non-positive values do not count down.</param>
        /// <param name="mayRotate">
        /// False while the system change must wait (for example another mandatory event started less than the
        /// minimum gap ago): the timer then holds at 0 without rotating and returns false, and the first later
        /// tick with <paramref name="mayRotate"/> true rotates (even with a zero delta).
        /// </param>
        public bool Tick(float deltaSeconds, bool mayRotate = true)
        {
            if (State != RadioModuleState.Unlocked)
                return false;
            if (OpenSecondsLeft > 0f)
            {
                if (deltaSeconds <= 0f)
                    return false;
                OpenSecondsLeft -= deltaSeconds;
                if (OpenSecondsLeft > 0f)
                    return false;
            }
            if (!mayRotate)
            {
                OpenSecondsLeft = 0f;
                return false;
            }
            Rotate();
            return true;
        }

        /// <summary>Dev hook: while Unlocked, runs the open timer out so the next allowed Tick rotates.</summary>
        public void MakeRotationDue()
        {
            if (State == RadioModuleState.Unlocked)
                OpenSecondsLeft = 0f;
        }

        /// <summary>The American system changes: new target and word, the sonar locks again.</summary>
        public void Rotate()
        {
            RadioTarget next = RadioTarget.Random(rng, settings.ranges, Target);
            for (int i = 0; i < 8 && next.FrequencyMatches(Left, Right); i++)
                next = RadioTarget.Random(rng, settings.ranges, Target);
            Target = next;
            words.Next();
            typed.Clear();
            Pressed = RadioDirection.None;
            OpenSecondsLeft = settings.openSeconds;
            SystemIndex++;
            State = RadioModuleState.Locked;
        }

        void Reevaluate()
        {
            if (State == RadioModuleState.Unlocked)
                return;
            State = Target.Matches(Left, Right, Pressed) ? RadioModuleState.Signal : RadioModuleState.Locked;
        }
    }
}
