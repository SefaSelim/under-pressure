using System.Collections.Generic;
using Mirror;
using UnderPressure.Interaction;
using UnderPressure.Player;
using UnderPressure.Radio;
using UnityEngine;

namespace UnderPressure.Oxygen
{
    /// <summary>
    /// Everything the players see and hear of the oxygen station (MAIN_GDD › Oksijen basınç istasyonu), on every peer,
    /// from the synced state of <see cref="OxygenStation"/>:
    /// <list type="bullet">
    /// <item>gauge needle (sprung, trembling in the danger zone), the 20-segment bar (green / yellow / red), the
    /// cylinders swelling from 50 % and glowing like heated iron from 75 %, the siren lamps (yellow 75–89, red from 90,
    /// spinning beacons) and the siren;</item>
    /// <item>the pumps: they go down as the gas leaves while both are held, spring back when let go; a lone player's
    /// pump does not move and the player is told a second player is needed;</item>
    /// <item>steam and "psss" from both valves while venting; steel groans as the pressure climbs;</item>
    /// <item>the burst at 100 %: flash, steam and shrapnel, a hard camera blow, deafness ringing, the screen going dark
    /// and "OKSİJEN BİTTİ" until the server restarts the game.</item>
    /// </list>
    /// The bar, lamps and siren run on a battery and ignore the power cut (user, 2026-11-28).
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(OxygenStation))]
    public sealed class OxygenPresenter : MonoBehaviour
    {
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");
        static readonly string[] Sides = { "A", "B" };
        static readonly string[] LampSides = { "L", "R" };

        public string stationName = "Oxygen_Station";

        OxygenStation station;
        public OxygenStation Station => station;
        public OxygenConfig Config => station != null ? station.config : null;

        // Parts.
        Transform root;
        Transform needle;
        Quaternion needleRest;
        readonly Renderer[] bar = new Renderer[20];
        readonly List<SkinnedMeshRenderer> swellers = new List<SkinnedMeshRenderer>();
        readonly List<int> swellIndex = new List<int>();
        readonly Renderer[] bottles = new Renderer[2];
        readonly Transform[] pumps = new Transform[2];
        readonly Vector3[] pumpRest = new Vector3[2];
        readonly Transform[] vents = new Transform[2];
        // Alarm: [side * 2 + tier], tier 0 = yellow, 1 = red.
        readonly Transform[] lampPivot = new Transform[4];
        readonly Quaternion[] lampRest = new Quaternion[4];
        readonly Renderer[] lampLens = new Renderer[4];
        readonly Renderer[] lampBulb = new Renderer[4];
        readonly float[] lampAngle = new float[4];
        Transform horn;
        MaterialPropertyBlock block;
        OxygenAudio audioFx;
        bool ready;

        // Shown state.
        float shown;                 // displayed pressure
        float syncedValue;
        float syncedAt;
        float needleAngle, needleVel;
        readonly float[] pumpT = new float[2];
        readonly float[] pumpV = new float[2];
        float heatAfterBurst;
        float nextGroanAt;

        // Local hands.
        int localHeld = -1;
        float pressedAt;
        float nextWarnAt;
        bool lowWarned;

        // Effects.
        readonly ParticleSystem[] steam = new ParticleSystem[2];
        ParticleSystem burstSteam, shrapnel;
        Light blastLight;
        float blastAt = -100f;
        bool blastShown;

        // Game-over overlay.
        Texture2D white;
        GUIStyle bigStyle, smallStyle;

        void Awake()
        {
            station = GetComponent<OxygenStation>();
            block = new MaterialPropertyBlock();
            station.OxygenEvent += OnOxygenEvent;
            station.PressureSynced += OnSynced;
        }

        void OnDestroy()
        {
            if (station != null)
            {
                station.OxygenEvent -= OnOxygenEvent;
                station.PressureSynced -= OnSynced;
            }
            if (white != null)
                Destroy(white);
        }

        void OnDisable() => localHeld = -1;

        void Start()
        {
            FindParts();
            BuildEffects();
            audioFx = gameObject.AddComponent<OxygenAudio>();
            audioFx.Init(Config, horn, vents[0], vents[1], transform);
            audioFx.InitRecorded(bottles[0] != null ? bottles[0].bounds.center : Center,
                                 bottles[1] != null ? bottles[1].bounds.center : Center, needle);
            OnSynced();
            shown = station.Pressure;
        }

        // ------------------------------------------------------------ parts

        void FindParts()
        {
            GameObject go = GameObject.Find(stationName);
            if (go == null)
            {
                Debug.LogError($"[O2] '{stationName}' not found in the scene.", this);
                return;
            }
            root = go.transform;
            var byName = new Dictionary<string, Transform>();
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                byName[t.name] = t;

            if (byName.TryGetValue("Oxygen_Gauge_Needle_Pivot", out needle))
                needleRest = needle.localRotation;
            else
                Debug.LogError("[O2] Oxygen_Gauge_Needle_Pivot not found.", this);

            for (int i = 0; i < 20; i++)
                if (!byName.TryGetValue($"O2_BarSeg_{i + 1:00}", out Transform seg) || !seg.TryGetComponent(out bar[i]))
                    Debug.LogError($"[O2] O2_BarSeg_{i + 1:00} not found.", this);

            foreach (SkinnedMeshRenderer smr in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                Mesh m = smr.sharedMesh;
                if (m == null || m.blendShapeCount == 0)
                    continue;
                int idx = m.GetBlendShapeIndex("Swell");
                swellers.Add(smr);
                swellIndex.Add(idx >= 0 ? idx : 0);
            }
            if (swellers.Count != 12)
                Debug.LogWarning($"[O2] {swellers.Count} swelling parts found (12 expected).", this);

            for (int s = 0; s < 2; s++)
            {
                if (byName.TryGetValue($"O2_{Sides[s]}_PressureBottle", out Transform b))
                    bottles[s] = b.GetComponent<Renderer>();
                if (bottles[s] == null)
                    Debug.LogError($"[O2] O2_{Sides[s]}_PressureBottle renderer not found.", this);

                if (byName.TryGetValue($"Oxygen_Release_{Sides[s]}_Pivot", out pumps[s]))
                {
                    pumpRest[s] = pumps[s].localPosition;
                    var control = pumps[s].GetComponent<OxygenPumpControl>();
                    if (control == null)
                        control = pumps[s].gameObject.AddComponent<OxygenPumpControl>();
                    control.Init(this, s);
                    var grips = new List<MeshFilter>();
                    foreach (MeshFilter mf in pumps[s].GetComponentsInChildren<MeshFilter>(true))
                        if (mf.name.Contains("Grip") || mf.name.Contains("Crosshead"))
                            grips.Add(mf);
                    if (grips.Count == 0)
                        grips.AddRange(pumps[s].GetComponentsInChildren<MeshFilter>(true));
                    BoxCollider bc = AimTriggerBox.Fit(pumps[s], grips, 0.05f);
                    if (bc != null)
                        bc.size *= 1.25f; // the handle is the target: be generous
                }
                else
                    Debug.LogError($"[O2] Oxygen_Release_{Sides[s]}_Pivot not found.", this);

                if (!byName.TryGetValue($"Oxygen_Vent_{Sides[s]}_Point", out vents[s]))
                    Debug.LogError($"[O2] Oxygen_Vent_{Sides[s]}_Point not found.", this);
            }

            for (int side = 0; side < 2; side++)
            for (int tier = 0; tier < 2; tier++)
            {
                int k = side * 2 + tier;
                string t = tier == 0 ? "Yellow" : "Red";
                if (byName.TryGetValue($"Oxygen_Alarm_{LampSides[side]}_{t}_Pivot", out lampPivot[k]))
                {
                    lampRest[k] = lampPivot[k].localRotation;
                    foreach (Renderer r in lampPivot[k].GetComponentsInChildren<Renderer>(true))
                        if (r.name.Contains("Bulb"))
                            lampBulb[k] = r;
                }
                else
                    Debug.LogError($"[O2] Oxygen_Alarm_{LampSides[side]}_{t}_Pivot not found.", this);
                if (byName.TryGetValue($"O2_Alarm_{LampSides[side]}_{t}Lens", out Transform lens))
                    lampLens[k] = lens.GetComponent<Renderer>();
                lampAngle[k] = Random.Range(0f, 360f);
            }
            byName.TryGetValue("Oxygen_Alarm_Horn_Point", out horn);
            ready = true;
        }

        // Middle of the station's meshes (the group pivot may sit at the submarine origin); the station object is set
        // there by the setup menu.
        Vector3 Center => transform.position;

        Vector3 SprayDir(int s) =>
            vents[s] != null ? vents[s].TransformDirection(new Vector3(s == 0 ? 0.85f : -0.85f, -0.53f, 0f)).normalized : Vector3.down;

        // ------------------------------------------------------------ effects

        void BuildEffects()
        {
            OxygenConfig cfg = Config;
            for (int s = 0; s < 2; s++)
            {
                if (vents[s] == null)
                    continue;
                steam[s] = MakeVentSteam(vents[s], cfg);
                steam[s].transform.rotation = Quaternion.LookRotation(SprayDir(s));
            }
            Transform at = transform; // the station object stands at the middle of the model
            burstSteam = MakeBurstSteam(at, cfg);
            shrapnel = MakeShrapnel(at, cfg);

            var lg = new GameObject("O2_BlastLight");
            lg.transform.SetParent(at, false);
            lg.transform.localPosition = Vector3.zero;
            blastLight = lg.AddComponent<Light>();
            blastLight.type = LightType.Point;
            blastLight.range = 9f;
            blastLight.color = new Color(1f, 0.82f, 0.62f);
            blastLight.intensity = 0f;
            blastLight.shadows = LightShadows.None;
            blastLight.enabled = false;
        }

        static ParticleSystem NewSystem(string name, Transform parent, Material mat, int max)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = ps.main;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.maxParticles = max;
            main.stopAction = ParticleSystemStopAction.None;
            var psr = go.GetComponent<ParticleSystemRenderer>();
            psr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            psr.receiveShadows = false;
            if (mat != null)
                psr.sharedMaterial = mat;
            return ps;
        }

        // Venting gas: a fast cold jet that slows in the air, widens and thins out; rate follows the pressure.
        ParticleSystem MakeVentSteam(Transform vent, OxygenConfig cfg)
        {
            ParticleSystem ps = NewSystem("O2_VentSteam", vent, cfg != null ? cfg.steamMaterial : null, 260);
            ParticleSystem.MainModule main = ps.main;
            main.loop = true;
            main.duration = 1f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.55f, 1.1f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2.4f, 4.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.07f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.92f, 0.95f, 1f, 0.55f), new Color(0.8f, 0.85f, 0.9f, 0.35f));
            main.gravityModifier = -0.04f; // cold gas lingers, barely rises

            ParticleSystem.EmissionModule em = ps.emission;
            em.rateOverTime = 0f;

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 9f;
            shape.radius = 0.006f;

            ParticleSystem.LimitVelocityOverLifetimeModule lv = ps.limitVelocityOverLifetime;
            lv.enabled = true;
            lv.limit = 0.4f;
            lv.dampen = 0.12f; // jet bleeds speed into the air

            ParticleSystem.NoiseModule noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.35f;
            noise.frequency = 2.2f;
            noise.scrollSpeed = 1.4f;
            noise.damping = true;

            ParticleSystem.SizeOverLifetimeModule sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.4f), new Keyframe(0.25f, 2.2f), new Keyframe(1f, 6f)));

            ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(new Color(0.85f, 0.88f, 0.92f), 1f) },
                      new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.9f, 0.08f), new GradientAlphaKey(0.35f, 0.5f), new GradientAlphaKey(0f, 1f) });
            col.color = g;

            ParticleSystem.RotationOverLifetimeModule rot = ps.rotationOverLifetime;
            rot.enabled = true;
            rot.z = new ParticleSystem.MinMaxCurve(-1.2f, 1.2f);
            return ps;
        }

        // The burst cloud: one heavy puff of gas filling the corner of the cabin, slow to clear.
        ParticleSystem MakeBurstSteam(Transform at, OxygenConfig cfg)
        {
            ParticleSystem ps = NewSystem("O2_BurstSteam", at, cfg != null ? cfg.steamMaterial : null, 160);
            ParticleSystem.MainModule main = ps.main;
            main.loop = false;
            main.duration = 0.5f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.6f, 3.6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2.5f, 7.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.25f, 0.6f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.95f, 0.96f, 1f, 0.75f), new Color(0.7f, 0.72f, 0.75f, 0.6f));
            main.gravityModifier = -0.02f;
            ParticleSystem.EmissionModule em = ps.emission;
            em.rateOverTime = 0f;
            em.SetBursts(new[] { new ParticleSystem.Burst(0f, 70, 90), new ParticleSystem.Burst(0.12f, 25, 35) });
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.25f;
            ParticleSystem.LimitVelocityOverLifetimeModule lv = ps.limitVelocityOverLifetime;
            lv.enabled = true;
            lv.limit = 0.3f;
            lv.dampen = 0.2f;
            ParticleSystem.SizeOverLifetimeModule sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(0.15f, 1.6f), new Keyframe(1f, 3.2f)));
            ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.93f, 0.8f), 0f), new GradientColorKey(new Color(0.8f, 0.8f, 0.82f), 0.2f),
                              new GradientColorKey(new Color(0.55f, 0.56f, 0.58f), 1f) },
                      new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.7f, 0.3f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            ParticleSystem.NoiseModule noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.5f;
            noise.frequency = 0.8f;
            noise.damping = true;
            return ps;
        }

        // Hot shrapnel: fast streaks off the torn steel, slowed by the air, falling and bouncing on the deck.
        ParticleSystem MakeShrapnel(Transform at, OxygenConfig cfg)
        {
            ParticleSystem ps = NewSystem("O2_Shrapnel", at, cfg != null ? cfg.sparkMaterial : null, 140);
            ParticleSystem.MainModule main = ps.main;
            main.loop = false;
            main.duration = 0.3f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 1.1f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(4f, 11f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.006f, 0.018f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.95f, 0.8f), new Color(1f, 0.65f, 0.25f));
            main.gravityModifier = 1.1f;
            ParticleSystem.EmissionModule em = ps.emission;
            em.rateOverTime = 0f;
            em.SetBursts(new[] { new ParticleSystem.Burst(0f, 70, 100), new ParticleSystem.Burst(0.06f, 15, 25) });
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.15f;
            ParticleSystem.LimitVelocityOverLifetimeModule lv = ps.limitVelocityOverLifetime;
            lv.enabled = true;
            lv.limit = 5f;
            lv.dampen = 0.25f;
            ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.97f, 0.85f), 0f), new GradientColorKey(new Color(1f, 0.55f, 0.12f), 0.4f),
                              new GradientColorKey(new Color(0.5f, 0.1f, 0.02f), 1f) },
                      new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.85f, 0.6f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            ParticleSystem.CollisionModule colm = ps.collision;
            colm.enabled = true;
            colm.type = ParticleSystemCollisionType.World;
            colm.quality = ParticleSystemCollisionQuality.Medium;
            colm.bounce = 0.3f;
            colm.dampen = 0.5f;
            colm.lifetimeLoss = 0.35f;
            colm.collidesWith = ~0;
            var psr = ps.GetComponent<ParticleSystemRenderer>();
            psr.renderMode = ParticleSystemRenderMode.Stretch;
            psr.velocityScale = 0.03f;
            psr.lengthScale = 1.6f;
            return ps;
        }

        // ------------------------------------------------------------ queries for the pumps

        static uint LocalNetId => NetworkClient.localPlayer != null ? NetworkClient.localPlayer.netId : 0;

        bool HeldByOther(int pump)
        {
            uint h = station.HolderOf(pump);
            return h != 0 && h != LocalNetId && localHeld != pump;
        }

        float VentMin => Config != null ? Config.ventMinPressure : 50f;

        public string HintFor(int pump)
        {
            if (station == null || station.Exploded)
                return null;
            if (HeldByOther(pump))
                return "diğer oyuncu tutuyor";
            if (station.Venting)
                return "basılı tut: boşaltılıyor";
            if (shown < VentMin)
                return $"basınç %{Mathf.FloorToInt(shown)}  ·  %{VentMin:0}’den itibaren boşaltılır";
            return "sol tık basılı tut  ·  iki pompa birlikte";
        }

        public string HoldLabelFor(int pump)
        {
            if (station == null || localHeld != pump)
                return null;
            if (station.Venting)
                return $"BOŞALTILIYOR  ·  %{Mathf.CeilToInt(shown)}";
            int other = 1 - pump;
            if (station.HolderOf(other) == 0 && !OxygenStation.DevPartner)
                return "kol inmiyor  ·  ikinci oyuncu diğer pompaya basmalı";
            if (shown < VentMin)
                return $"basınç düşük  ·  %{Mathf.FloorToInt(shown)} (en az %{VentMin:0})";
            return "basılı tut…";
        }

        public bool LocalPress(int pump)
        {
            if (station == null || station.Exploded || pump < 0 || pump > 1)
                return false;
            if (HeldByOther(pump))
            {
                if (audioFx != null && pumps[pump] != null)
                    audioFx.Play(OxygenAudio.Cue.PumpLocked, pumps[pump].position, 0.6f);
                return false;
            }
            localHeld = pump;
            pressedAt = Time.time;
            nextWarnAt = Time.time + (Config != null ? Config.lonePressWarnDelay : 0.3f);
            lowWarned = false;
            station.RequestPress(pump);
            return true;
        }

        public void LocalRelease(int pump)
        {
            // Always tell the server (it checks who holds the pump), also after the local hold was already given up.
            if (localHeld == pump)
                localHeld = -1;
            if (station != null)
                station.RequestRelease(pump);
        }

        // ------------------------------------------------------------ server events

        void OnSynced()
        {
            syncedValue = station.Pressure;
            syncedAt = Time.time;
        }

        void OnOxygenEvent(OxygenEventKind kind, int pump, uint actor)
        {
            bool mine = actor != 0 && actor == LocalNetId;
            Vector3 at = pump >= 0 && pump < 2 && pumps[pump] != null ? pumps[pump].position : Center;
            switch (kind)
            {
                case OxygenEventKind.PumpDown:
                    if (audioFx != null) audioFx.Play(OxygenAudio.Cue.PumpEngage, at, 0.55f);
                    if (mine) ViewKick.Add(3f, 0f);
                    break;
                case OxygenEventKind.PumpUp:
                    if (audioFx != null) audioFx.Play(OxygenAudio.Cue.PumpRelease, at, 0.6f);
                    break;
                case OxygenEventKind.VentStarted:
                    for (int s = 0; s < 2; s++)
                    {
                        // The second valve a beat after the first, both handles start their push down.
                        if (audioFx != null && vents[s] != null)
                            audioFx.PlayLater(OxygenAudio.Cue.ValveOpen, vents[s].position, 0.9f, s * 0.08f);
                        if (audioFx != null && pumps[s] != null)
                            audioFx.PlayLater(OxygenAudio.Cue.PumpPush, pumps[s].position, 0.8f, 0.05f + s * 0.03f);
                        if (steam[s] != null)
                        {
                            steam[s].Emit(24); // the first gush
                            steam[s].Play();
                        }
                        pumpV[s] += 1.6f; // the handles bite down
                    }
                    if (localHeld >= 0) ViewKick.Add(9f, localHeld == 0 ? -3f : 3f);
                    break;
                case OxygenEventKind.VentStopped:
                case OxygenEventKind.VentFinished:
                    for (int s = 0; s < 2; s++)
                        if (audioFx != null && vents[s] != null)
                            audioFx.Play(OxygenAudio.Cue.ValveClose, vents[s].position, kind == OxygenEventKind.VentFinished ? 0.9f : 0.7f);
                    if (kind == OxygenEventKind.VentFinished && localHeld >= 0)
                        ViewKick.Add(-5f, 0f); // the handle bottoms out
                    break;
                case OxygenEventKind.Exploded:
                    Blast();
                    break;
            }
        }

        void Blast()
        {
            if (blastShown)
                return;
            blastShown = true;
            blastAt = Time.time;
            OxygenConfig cfg = Config;
            Vector3 c = Center;
            if (audioFx != null)
            {
                audioFx.Kill();
                audioFx.Play(OxygenAudio.Cue.Blast, c, 1f);
            }
            if (burstSteam != null) { burstSteam.Clear(true); burstSteam.Play(true); }
            if (shrapnel != null) { shrapnel.Clear(true); shrapnel.Play(true); }
            for (int s = 0; s < 2; s++)
                if (steam[s] != null) steam[s].Stop(true, ParticleSystemStopBehavior.StopEmitting);
            if (blastLight != null) blastLight.enabled = true;

            Camera cam = Camera.main;
            float d = cam != null ? Vector3.Distance(cam.transform.position, c) : 5f;
            float near = Mathf.Clamp01(1f - (d - 1f) / 9f) * 0.75f + 0.25f; // the whole hull feels it
            float pitch = (cfg != null ? cfg.blastKickPitch : 90f) * near;
            float roll = (cfg != null ? cfg.blastKickRoll : 70f) * near;
            ViewKick.Add(pitch, Random.value < 0.5f ? -roll : roll);
            needleVel += 2400f * Mathf.Sign(cfg != null ? cfg.needleDegreesPerPercent : -2.7f); // slams against the stop
            heatAfterBurst = 1f;
            localHeld = -1;
        }

        // ------------------------------------------------------------ per frame

        float PredictedPressure()
        {
            if (station.Exploded)
                return 100f;
            if (station.Venting && station.VentDuration > 0f)
            {
                double u = (NetworkTime.time - station.VentStartTime) / station.VentDuration;
                return station.VentStartPressure * (1f - Mathf.Clamp01((float)u));
            }
            if (station.isServer || !station.Filling)
                return station.Pressure;
            // Between updates the client runs the same curve forward a little so the needle never steps.
            float ahead = Mathf.Min(Time.time - syncedAt, 0.5f);
            return Mathf.Min(syncedValue + station.FillRate(syncedValue) * ahead, 99.9f);
        }

        void Update()
        {
            if (!ready || station == null || !station.isClient)
                return;
            float dt = Time.deltaTime;
            float now = Time.time;
            OxygenConfig cfg = Config;
            if (station.Exploded && !blastShown)
                Blast(); // the burst event was missed (late join, dropped message): show it from the synced state
            float target = PredictedPressure();
            shown = station.Exploded ? shown : target;

            UpdateLocalHands(now, cfg);
            UpdateNeedle(dt, cfg);
            UpdateBar(now, cfg);
            UpdateCylinders(now, dt);
            UpdateAlarm(dt, cfg);
            UpdatePumps(dt, cfg);
            UpdateSteam(dt);
            UpdateGroans(now);
            if (audioFx != null)
                audioFx.UpdatePressureSounds(shown, station.Venting, blastShown, dt);
            UpdateBlast(now);
        }

        void UpdateLocalHands(float now, OxygenConfig cfg)
        {
            if (localHeld < 0 || station.Exploded)
                return;
            // Looked or walked away from the handle with the button still down: let go.
            Camera cam = Camera.main;
            if (cam != null && pumps[localHeld] != null)
            {
                float reach = (cfg != null ? cfg.reachMeters : 2.2f) + 0.6f;
                Vector3 to = pumps[localHeld].position - cam.transform.position;
                if (to.sqrMagnitude > reach * reach || Vector3.Angle(cam.transform.forward, to) > 35f)
                {
                    LocalRelease(localHeld);
                    return;
                }
            }
            // The server did not give us the pump (the other player was first): let go.
            if (now - pressedAt > 0.6f && station.HolderOf(localHeld) != LocalNetId)
            {
                station.RequestRelease(localHeld); // a late acceptance must not leave the pump held
                localHeld = -1;
                return;
            }
            if (station.Venting || now < nextWarnAt)
                return;
            bool alone = station.HolderOf(1 - localHeld) == 0 && !OxygenStation.DevPartner;
            if (alone)
            {
                StationInteractor.Flash("İKİNCİ OYUNCU GEREKLİ", "iki pompa aynı anda basılı tutulmalı", 2f);
                if (audioFx != null && pumps[localHeld] != null)
                    audioFx.Play(OxygenAudio.Cue.PumpLocked, pumps[localHeld].position, 0.85f);
                ViewKick.Add(2.5f, localHeld == 0 ? 1.5f : -1.5f); // the handle refuses: a dull jolt in the arms
                nextWarnAt = now + 2.8f;
            }
            else if (shown < VentMin && !lowWarned)
            {
                lowWarned = true;
                StationInteractor.Flash("BASINÇ DÜŞÜK", $"%{VentMin:0}’den önce boşaltılamaz", 1.8f);
                if (audioFx != null && pumps[localHeld] != null)
                    audioFx.Play(OxygenAudio.Cue.PumpLocked, pumps[localHeld].position, 0.7f);
            }
        }

        void UpdateNeedle(float dt, OxygenConfig cfg)
        {
            if (needle == null)
                return;
            float per = cfg != null ? cfg.needleDegreesPerPercent : -2.7f;
            float p = shown;
            if (blastShown)
                p = Time.time - blastAt < 0.12f ? 100f : 0f; // slams over, then falls dead
            float goal = per * p;
            // In the danger zone the needle trembles with the gas.
            float danger = Mathf.InverseLerp(70f, 100f, p);
            if (danger > 0f && !blastShown)
                goal += Mathf.Sign(per) * (Mathf.PerlinNoise(Time.time * 9f, 0.3f) - 0.5f) * 6f * danger * danger;
            // Under-damped spring: a little overshoot when it jumps (vent start, burst), none at the slow climb.
            float h = Mathf.Min(dt, 0.05f);
            float acc = (goal - needleAngle) * 420f - needleVel * 26f;
            needleVel += acc * h;
            needleAngle += needleVel * h;
            float lo = Mathf.Min(0f, per * 104f), hi = Mathf.Max(0f, per * 104f);
            if (needleAngle < lo || needleAngle > hi)
            {
                needleAngle = Mathf.Clamp(needleAngle, lo, hi);
                needleVel *= -0.35f; // bounces off the stop pin
            }
            needle.localRotation = needleRest * Quaternion.Euler(0f, needleAngle, 0f);
        }

        void UpdateBar(float now, OxygenConfig cfg)
        {
            float em = cfg != null ? cfg.barEmission : 1.6f;
            int top = Mathf.Clamp(Mathf.FloorToInt(shown / 5f), 0, 19);
            for (int i = 0; i < 20; i++)
            {
                Renderer r = bar[i];
                if (r == null)
                    continue;
                bool lit = !blastShown && shown >= i * 5f;
                if (!lit)
                {
                    r.SetPropertyBlock(null);
                    continue;
                }
                Color c = i >= 18 ? (cfg != null ? cfg.barRed : new Color(1f, 0.22f, 0.15f))
                        : i >= 15 ? (cfg != null ? cfg.barYellow : new Color(1f, 0.76f, 0.15f))
                        : (cfg != null ? cfg.barGreen : new Color(0.35f, 0.88f, 0.43f));
                float k = em;
                if (i == top)
                    k *= 0.75f + 0.25f * Mathf.Sin(now * 7f); // the leading segment breathes
                block.Clear();
                block.SetColor(BaseColorId, c);
                block.SetColor(EmissionId, c * k);
                r.SetPropertyBlock(block);
            }
        }

        void UpdateCylinders(float now, float dt)
        {
            float p = blastShown ? 0f : shown;
            float maxW = Config != null ? Config.swellMaxWeight : 90f;
            float w = maxW * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(50f, 100f, p));
            // Close to bursting the steel breathes: the bands strain in and out.
            float strain = Mathf.InverseLerp(85f, 100f, p);
            if (strain > 0f)
                w *= 1f + 0.05f * strain * Mathf.Sin(now * Mathf.Lerp(5f, 14f, strain));
            for (int i = 0; i < swellers.Count; i++)
                if (swellers[i] != null)
                    swellers[i].SetBlendShapeWeight(swellIndex[i], w);

            float heat = blastShown ? heatAfterBurst : Heat(p);
            float glow = blastShown ? heatAfterBurst : Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(78f, 99f, p));
            if (blastShown)
                heatAfterBurst = Mathf.Max(0f, heatAfterBurst - dt * 0.35f);
            for (int s = 0; s < 2; s++)
            {
                if (bottles[s] == null)
                    continue;
                if (heat <= 0.001f)
                {
                    bottles[s].SetPropertyBlock(null);
                    continue;
                }
                block.Clear();
                block.SetColor(BaseColorId, Color.Lerp(Color.white, new Color(0.46f, 0.25f, 0.22f), heat));
                block.SetColor(EmissionId, new Color(0.36f, 0.12f, 0.015f) * glow * (1f + 0.15f * strain * Mathf.Sin(now * 11f + s)));
                bottles[s].SetPropertyBlock(block);
            }
        }

        // Heat ramp from the GDD hookup: (70, 0) (75, 0.22) (85, 0.72) (90, 0.88) (99, 1).
        static float Heat(float p)
        {
            if (p <= 70f) return 0f;
            if (p <= 75f) return Mathf.Lerp(0f, 0.22f, (p - 70f) / 5f);
            if (p <= 85f) return Mathf.Lerp(0.22f, 0.72f, (p - 75f) / 10f);
            if (p <= 90f) return Mathf.Lerp(0.72f, 0.88f, (p - 85f) / 5f);
            return Mathf.Lerp(0.88f, 1f, Mathf.Clamp01((p - 90f) / 9f));
        }

        void UpdateAlarm(float dt, OxygenConfig cfg)
        {
            float yellow = cfg != null ? cfg.alarmYellow : 75f;
            float red = cfg != null ? cfg.alarmRed : 90f;
            int tier = blastShown ? 0 : shown >= red ? 2 : shown >= yellow ? 1 : 0;
            if (audioFx != null)
                audioFx.SetSiren(tier, dt);
            for (int k = 0; k < 4; k++)
            {
                int lampTier = (k & 1) + 1; // 1 yellow, 2 red
                bool on = tier == lampTier;
                if (lampPivot[k] != null && on)
                {
                    float spin = lampTier == 2 ? (cfg != null ? cfg.spinRed : 720f) : (cfg != null ? cfg.spinYellow : 360f);
                    lampAngle[k] = (lampAngle[k] + spin * dt) % 360f;
                    lampPivot[k].localRotation = lampRest[k] * Quaternion.Euler(0f, 0f, lampAngle[k]);
                }
                Color c = lampTier == 2 ? (cfg != null ? cfg.alarmRedColor : new Color(1f, 0.08f, 0.04f))
                                        : (cfg != null ? cfg.alarmYellowColor : new Color(1f, 0.66f, 0.06f));
                // A rotating beacon: the lens flares each time the reflector sweeps past the viewer side.
                float sweep = on ? 0.55f + 0.45f * Mathf.Pow(Mathf.Max(0f, Mathf.Cos(lampAngle[k] * Mathf.Deg2Rad)), 3f) : 0f;
                SetLamp(lampLens[k], on, c, 1.1f * (0.6f + sweep));
                SetLamp(lampBulb[k], on, c, 3f);
            }
        }

        void SetLamp(Renderer r, bool on, Color c, float k)
        {
            if (r == null)
                return;
            if (!on)
            {
                r.SetPropertyBlock(null);
                return;
            }
            block.Clear();
            block.SetColor(EmissionId, c * k);
            r.SetPropertyBlock(block);
        }

        void UpdatePumps(float dt, OxygenConfig cfg)
        {
            float travel = cfg != null ? cfg.pumpTravel : 0.16f;
            float goal = 0f;
            if (station.Venting && !blastShown && station.VentStartPressure > 0f)
                goal = 0.12f + 0.88f * Mathf.Clamp01(1f - shown / station.VentStartPressure);
            float h = Mathf.Min(dt, 0.05f);
            for (int s = 0; s < 2; s++)
            {
                if (pumps[s] == null)
                    continue;
                // Pressed: follows the drop firmly. Let go: the spring throws it up with one small bounce.
                float stiff = station.Venting ? 260f : 520f;
                float damp = station.Venting ? 32f : 22f;
                float acc = (goal - pumpT[s]) * stiff - pumpV[s] * damp;
                pumpV[s] += acc * h;
                pumpT[s] += pumpV[s] * h;
                if (pumpT[s] < -0.04f) { pumpT[s] = -0.04f; pumpV[s] = 0f; }
                if (pumpT[s] > 1f) { pumpT[s] = 1f; pumpV[s] = 0f; }
                pumps[s].localPosition = pumpRest[s] + new Vector3(0f, 0f, -travel * pumpT[s]);
            }
        }

        void UpdateSteam(float dt)
        {
            float level = 0f;
            float pitch = 1f;
            if (station.Venting && !blastShown)
            {
                // Strongest at the start, thinning out as the cylinders empty.
                float frac = station.VentStartPressure > 0f ? shown / station.VentStartPressure : 0f;
                level = 0.45f + 0.55f * frac;
                pitch = shown / 100f;
            }
            if (audioFx != null)
                audioFx.SetHiss(level, pitch, dt);
            for (int s = 0; s < 2; s++)
            {
                if (steam[s] == null)
                    continue;
                ParticleSystem.EmissionModule em = steam[s].emission;
                em.rateOverTime = level * 150f;
                if (level > 0f)
                {
                    ParticleSystem.MainModule main = steam[s].main;
                    main.startSpeed = new ParticleSystem.MinMaxCurve(1.6f + 2.4f * level, 2.6f + 3.2f * level);
                    if (!steam[s].isPlaying)
                        steam[s].Play();
                }
            }
        }

        void UpdateGroans(float now)
        {
            if (blastShown || shown < 50f || audioFx == null)
            {
                nextGroanAt = Mathf.Max(nextGroanAt, now + 2f);
                return;
            }
            if (now < nextGroanAt)
                return;
            float u = Mathf.InverseLerp(50f, 100f, shown);
            nextGroanAt = now + Mathf.Lerp(9f, 1.4f, u) * Random.Range(0.7f, 1.3f);
            int s = Random.Range(0, 2);
            Vector3 at = bottles[s] != null ? bottles[s].bounds.center : Center;
            audioFx.Play(OxygenAudio.Cue.Groan, at, Mathf.Lerp(0.35f, 1f, u));
            Camera cam = Camera.main;
            if (u > 0.7f && cam != null && Vector3.Distance(cam.transform.position, at) < 3f)
                ViewKick.Add(1.2f * u, Random.Range(-1f, 1f) * u); // the deck shudders under your feet
        }

        void UpdateBlast(float now)
        {
            if (!blastShown || blastLight == null)
                return;
            float t = now - blastAt;
            if (t > 0.2f && t - Time.deltaTime <= 0.2f && audioFx != null)
                audioFx.Play(OxygenAudio.Cue.Ringing, Center, 1f);
            // Light: hot white peak on the burst frame, a fast fall, a short orange afterglow.
            float i = t < 0.016f ? 60f : 60f * Mathf.Exp(-(t - 0.016f) * 14f) + 6f * Mathf.Exp(-t * 2.5f);
            blastLight.intensity = i;
            blastLight.color = Color.Lerp(new Color(1f, 0.95f, 0.85f), new Color(1f, 0.5f, 0.2f), Mathf.Clamp01(t * 3f));
            if (t > 2.5f)
                blastLight.enabled = false;
        }

        // ------------------------------------------------------------ game over

        void OnGUI()
        {
            if (!blastShown || station == null)
                return;
            if (white == null)
            {
                white = new Texture2D(1, 1);
                white.SetPixel(0, 0, Color.white);
                white.Apply();
            }
            OxygenConfig cfg = Config;
            float t = Time.time - blastAt;
            var screen = new Rect(0f, 0f, Screen.width, Screen.height);
            GUI.depth = -1000;

            // Frame 0–20: white-out. Then the dark closes in over ~1.4 s.
            float whiteA = Mathf.Clamp01(1f - t / 0.35f) * 0.9f;
            float darkA = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.5f, 1.9f, t));
            GUI.color = new Color(0.04f, 0f, 0f, darkA);
            GUI.DrawTexture(screen, white);
            if (whiteA > 0f)
            {
                GUI.color = new Color(1f, 0.96f, 0.9f, whiteA);
                GUI.DrawTexture(screen, white);
            }

            float textA = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1.2f, 2.0f, t));
            if (textA > 0f)
            {
                GUI.color = Color.white;   // the dark overlay's tint above would otherwise turn the red title black
                EnsureStyles(cfg);
                float scale = Mathf.Max(1f, Screen.height / 1080f);
                bigStyle.fontSize = Mathf.RoundToInt(92 * scale);
                smallStyle.fontSize = Mathf.RoundToInt(30 * scale);
                float cy = Screen.height * 0.42f;
                // The title arrives a little large and settles (fast in, slow out).
                float settle = 1f + 0.08f * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1.2f, 2.2f, t)));
                Matrix4x4 keep = GUI.matrix;
                GUIUtility.ScaleAroundPivot(new Vector2(settle, settle), new Vector2(Screen.width * 0.5f, cy));
                Label(new Rect(0f, cy - 60f * scale, Screen.width, 120f * scale), "OKSİJEN BİTTİ", bigStyle,
                      new Color(1f, 0.22f, 0.14f, textA), scale);
                GUI.matrix = keep;
                Label(new Rect(0f, cy + 62f * scale, Screen.width, 40f * scale), "oksijen tüpleri patladı", smallStyle,
                      new Color(1f, 0.85f, 0.8f, 0.85f * textA), scale);
                float total = cfg != null ? cfg.restartSeconds : 6f;
                int left = Mathf.Max(0, Mathf.CeilToInt(total - (float)(NetworkTime.time - station.ExplodedAt)));
                Label(new Rect(0f, cy + 108f * scale, Screen.width, 40f * scale),
                      left > 0 ? $"oyun yeniden başlıyor…  {left}" : "oyun yeniden başlıyor…", smallStyle,
                      new Color(1f, 1f, 1f, 0.6f * textA), scale);
            }
            GUI.color = Color.white;
        }

        void Label(Rect r, string text, GUIStyle style, Color c, float scale)
        {
            style.normal.textColor = new Color(0f, 0f, 0f, 0.75f * c.a);
            GUI.Label(new Rect(r.x + 3f * scale, r.y + 3f * scale, r.width, r.height), text, style);
            style.normal.textColor = c;
            GUI.Label(r, text, style);
        }

        void EnsureStyles(OxygenConfig cfg)
        {
            if (bigStyle != null)
                return;
            bigStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            if (cfg != null && cfg.endFont != null)
                bigStyle.font = cfg.endFont;
            smallStyle = new GUIStyle(bigStyle) { fontStyle = FontStyle.Normal };
        }
    }
}
