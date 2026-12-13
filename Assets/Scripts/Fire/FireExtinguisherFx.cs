using UnityEngine;

namespace UnderPressure.Fire
{
    /// <summary>
    /// The foam of one bottle (MAIN_GDD › Yangın söndürme): a fat first blast, a narrow wet jet that slows and swells in
    /// the air, droplets, a little mist, and the landings that leave <see cref="FoamBlobs"/>. Built in code, drawn on
    /// every peer from the same "is spraying" state; nothing networked.
    /// </summary>
    /// <remarks>
    /// All layers are lit and off-white (no glow in a dark cabin). At most 142 particles per bottle. The jet's life is
    /// cut to the first thing in its way, so no foam comes out behind a bulkhead.
    /// </remarks>
    public sealed class FireExtinguisherFx
    {
        const float MaxFlight = 0.66f;     // seconds
        const float FoamGravity = 0.4f;    // share of g
        const int Segments = 4;

        static readonly Unity.Profiling.ProfilerMarker JetMarker = new Unity.Profiling.ProfilerMarker("Foam.Jet");
        readonly FireExtinguisherConfig cfg;
        readonly GameObject root;
        readonly ParticleSystem blast, jet, drops, mist;
        static readonly RaycastHit[] hits = new RaycastHit[16];
        float level, blobDue, dripAt;
        int dripsLeft;

        /// <summary>How open the jet is, 0..1 (snaps open, closes in 0.15 s).</summary>
        public float Level => level;

        public FireExtinguisherFx(Transform parent, FireExtinguisherConfig config)
        {
            cfg = config;
            root = new GameObject("Extinguisher_Foam");
            root.transform.SetParent(parent, false);
            blast = MakeBlast();
            jet = MakeJet();
            drops = MakeDrops();
            mist = MakeMist();
        }

        public void Destroy()
        {
            if (root != null) Object.Destroy(root);
        }

        /// <summary>The first blast: the biggest, densest moment.</summary>
        public void Blast(Vector3 tip, Vector3 dir)
        {
            root.transform.SetPositionAndRotation(tip, Quaternion.LookRotation(dir));
            blast.Emit(Random.Range(6, 9));
            drops.Emit(4);
            blobDue = 1f;
            dripsLeft = 0;
        }

        /// <summary>The lever is let go (or the bottle is empty): a few lumps fall off the nozzle.</summary>
        public void Dribble(bool empty)
        {
            dripsLeft = empty ? 4 : 3;
            dripAt = Time.time + 0.12f;
            if (empty)
                mist.Emit(5);   // the last "pff" is mostly air
        }

        /// <summary>Every frame while the bottle is carried, and until <see cref="Level"/> is back at 0.</summary>
        /// <param name="flow">0..1, how strongly it comes out now (coughs included).</param>
        /// <param name="carrier">Their own body never stops the jet.</param>
        /// <param name="far">Too far from the camera to see the mist; fewer lumps will do.</param>
        /// <returns>True in the frame a drop falls off the nozzle.</returns>
        public bool Step(bool on, float flow, float charge, Vector3 tip, Vector3 dir, Transform carrier, FoamBlobs blobs, float dt, bool far = false)
        {
            using var scope = JetMarker.Auto();
            root.transform.SetPositionAndRotation(tip, Quaternion.LookRotation(dir));
            level = Mathf.MoveTowards(level, on ? 1f : 0f, dt / (on ? 0.04f : 0.15f));
            float strength = level * (on ? flow : 1f);
            float foam = strength * (on && charge < 0.05f ? 0.35f : 1f);   // the last drops are mostly air
            Rate(jet, cfg.jetRate * foam);
            Rate(drops, cfg.dropletRate * strength);
            Rate(mist, level > 0f && !far ? cfg.mistRate * (0.4f + 0.6f * strength) : 0f);

            if (level > 0f)
            {
                float speed = cfg.jetSpeed * Mathf.Lerp(0.45f, 1f, strength);
                bool blocked = Trace(tip, dir, speed, carrier, blobs.Surface, out _, out float reach);
                float life = blocked ? Mathf.Clamp(reach + 0.03f, 0.04f, MaxFlight) : MaxFlight;
                ParticleSystem.MainModule m = jet.main;
                m.startLifetime = new ParticleSystem.MinMaxCurve(life * 0.82f, life);
                m.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.88f, speed * 1.04f);
                // Droplets and mist stop at the same wall.
                ParticleSystem.MainModule dm = drops.main;
                dm.startLifetime = new ParticleSystem.MinMaxCurve(Mathf.Min(0.3f, life), Mathf.Min(0.6f, life * 1.2f));

                blobDue += cfg.blobRate * (far ? 0.5f : 1f) * foam * dt;
                for (int guard = 0; blobDue >= 1f && guard < 8; guard++)
                {
                    blobDue -= 1f;
                    Vector2 c = Random.insideUnitCircle * Mathf.Tan(cfg.jetAngle * 1.6f * Mathf.Deg2Rad);
                    Vector3 d = root.transform.TransformDirection(new Vector3(c.x, c.y, 1f)).normalized;
                    if (!Trace(tip, d, speed, carrier, blobs.Surface, out RaycastHit hit, out float t))
                        continue;
                    if (hit.collider is CharacterController)
                        Splash(hit.point, hit.normal);   // foam does not stick to people
                    else
                        blobs.Land(hit.point, hit.normal, t, Mathf.Lerp(0.6f, 1f, strength));
                }
                blobDue = Mathf.Min(blobDue, 1f);
            }

            if (dripsLeft <= 0 || Time.time < dripAt)
                return false;
            dripsLeft--;
            dripAt = Time.time + Random.Range(0.14f, 0.34f);
            drops.Emit(new ParticleSystem.EmitParams
            {
                position = tip, velocity = dir * 0.35f + Vector3.down * 0.2f, startSize = Random.Range(0.018f, 0.03f),
                startLifetime = 0.55f,
            }, 1);
            return true;
        }

        void Splash(Vector3 at, Vector3 normal)
        {
            for (int i = 0; i < 2; i++)
                drops.Emit(new ParticleSystem.EmitParams
                {
                    position = at, velocity = (normal + Random.insideUnitSphere * 0.8f) * Random.Range(0.8f, 1.8f),
                    startLifetime = 0.4f,
                }, 1);
        }

        // Follows the arc of the foam (air drag, some gravity) in a few straight pieces to the first thing that is seen
        // there, or a player. The simple colliders count only while the visible surface is not ready.
        bool Trace(Vector3 from, Vector3 dir, float speed, Transform carrier, FoamSurface seen, out RaycastHit hit, out float time)
        {
            hit = default;
            Vector3 a = from;
            float k = Mathf.Max(0.1f, cfg.jetDrag), ta = 0f;
            for (int i = 1; i <= Segments; i++)
            {
                float t = MaxFlight * i / Segments;
                Vector3 b = from + dir * (speed * (1f - Mathf.Exp(-k * t)) / k) + Vector3.down * (0.5f * 9.81f * FoamGravity * t * t);
                Vector3 d = b - a;
                float len = Mathf.Max(d.magnitude, 1e-5f);
                int n = Physics.RaycastNonAlloc(a, d / len, hits, len, ~0, QueryTriggerInteraction.Ignore);
                float best = float.MaxValue;
                if (seen != null && seen.Raycast(a, d / len, len, out RaycastHit visible))
                {
                    best = visible.distance;
                    hit = visible;
                }
                for (int h = 0; h < n; h++)
                    if (hits[h].distance < best && (seen == null || hits[h].collider is CharacterController) && (carrier == null || !hits[h].collider.transform.IsChildOf(carrier)))
                    {
                        best = hits[h].distance;
                        hit = hits[h];
                    }
                if (best < float.MaxValue)
                {
                    time = Mathf.Lerp(ta, t, best / len);
                    return true;
                }
                a = b;
                ta = t;
            }
            time = MaxFlight;
            return false;
        }

        static void Rate(ParticleSystem ps, float perSecond)
        {
            ParticleSystem.EmissionModule em = ps.emission;
            em.rateOverTime = perSecond;
            if (perSecond > 0f && !ps.isPlaying)
                ps.Play();
        }

        // ------------------------------------------------------------ layers

        ParticleSystem New(string name, int max)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root.transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = ps.main;
            main.playOnAwake = false;
            main.loop = true;
            main.duration = 1f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.maxParticles = max;
            main.stopAction = ParticleSystemStopAction.None;
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            ParticleSystem.EmissionModule em = ps.emission;
            em.rateOverTime = 0f;
            // One of the four lumps on the sheet per particle.
            ParticleSystem.TextureSheetAnimationModule sheet = ps.textureSheetAnimation;
            sheet.enabled = true;
            sheet.numTilesX = 2;
            sheet.numTilesY = 2;
            sheet.startFrame = new ParticleSystem.MinMaxCurve(0f, 0.999f);
            sheet.frameOverTime = new ParticleSystem.MinMaxCurve(0f);
            var psr = go.GetComponent<ParticleSystemRenderer>();
            psr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            psr.receiveShadows = true;
            psr.sortMode = ParticleSystemSortMode.Distance;
            psr.sharedMaterial = cfg.sprayMaterial;
            return ps;
        }

        Color Foam(float shade, float alpha) =>
            new Color(cfg.foamColor.r * shade, cfg.foamColor.g * shade, cfg.foamColor.b * shade, alpha);

        static void Cone(ParticleSystem ps, float angle, float radius)
        {
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = angle;
            shape.radius = radius;
        }

        static void Grow(ParticleSystem ps, params Keyframe[] keys)
        {
            ParticleSystem.SizeOverLifetimeModule sol = ps.sizeOverLifetime;
            sol.enabled = true;
            float max = 0f;
            foreach (Keyframe k in keys) max = Mathf.Max(max, k.value);
            for (int i = 0; i < keys.Length; i++) keys[i].value /= max;
            sol.size = new ParticleSystem.MinMaxCurve(max, new AnimationCurve(keys));
        }

        static void Fade(ParticleSystem ps, params GradientAlphaKey[] alpha)
        {
            ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, alpha);
            col.color = g;
        }

        // Air drag as a damped speed limit: Unity damps about 30 times a second.
        static void Drag(ParticleSystem ps, float perSecond, float downTo)
        {
            ParticleSystem.LimitVelocityOverLifetimeModule lv = ps.limitVelocityOverLifetime;
            lv.enabled = true;
            lv.limit = downTo;
            lv.dampen = 1f - Mathf.Exp(-perSecond / 30f);
        }

        static void Spin(ParticleSystem ps, float radiansPerSecond)
        {
            ParticleSystem.RotationOverLifetimeModule rot = ps.rotationOverLifetime;
            rot.enabled = true;
            rot.z = new ParticleSystem.MinMaxCurve(-radiansPerSecond, radiansPerSecond);
        }

        ParticleSystem MakeBlast()
        {
            ParticleSystem ps = New("Foam_Blast", 10);
            ParticleSystem.MainModule main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.08f, 0.13f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, 4.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.07f, 0.13f);
            main.startColor = new ParticleSystem.MinMaxGradient(Foam(1.04f, 1f), Foam(0.92f, 1f));
            Cone(ps, 22f, 0.008f);
            Grow(ps, new Keyframe(0f, 0.7f), new Keyframe(0.3f, 1.7f), new Keyframe(1f, 1.2f));
            Fade(ps, new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.9f, 0.5f), new GradientAlphaKey(0f, 1f));
            Spin(ps, 4f);
            return ps;
        }

        // The jet itself: a dense wet rope near the nozzle, opening into lumps as it slows.
        ParticleSystem MakeJet()
        {
            ParticleSystem ps = New("Foam_Jet", 96);
            ParticleSystem.MainModule main = ps.main;
            main.startLifetime = MaxFlight;
            main.startSpeed = cfg.jetSpeed;
            main.startSize = new ParticleSystem.MinMaxCurve(0.045f, 0.075f);
            main.startColor = new ParticleSystem.MinMaxGradient(Foam(1f, 0.95f), Foam(0.86f, 0.85f));
            main.gravityModifier = FoamGravity;
            Cone(ps, cfg.jetAngle, 0.005f);
            Drag(ps, cfg.jetDrag, 0.6f);
            Grow(ps, new Keyframe(0f, 0.7f), new Keyframe(0.35f, 1.5f), new Keyframe(1f, 3f));
            Fade(ps, new GradientAlphaKey(0.95f, 0f), new GradientAlphaKey(0.85f, 0.6f), new GradientAlphaKey(0f, 1f));
            Spin(ps, 2.5f);
            return ps;
        }

        ParticleSystem MakeDrops()
        {
            ParticleSystem ps = New("Foam_Drops", 18);
            ParticleSystem.MainModule main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(3.5f, 8f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.007f, 0.016f);
            main.startColor = new ParticleSystem.MinMaxGradient(Foam(1.02f, 1f), Foam(0.85f, 1f));
            main.gravityModifier = 1f;
            main.startRotation = 0f;
            Cone(ps, cfg.jetAngle * 2.6f, 0.006f);
            Drag(ps, 1.2f, 1f);
            Grow(ps, new Keyframe(0f, 1f), new Keyframe(0.7f, 0.9f), new Keyframe(1f, 0f));
            return ps;   // plain billboards: stretched ones turn their lit side away and read as black specks
        }

        ParticleSystem MakeMist()
        {
            ParticleSystem ps = New("Foam_Mist", 18);
            ParticleSystem.MainModule main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1f, 1.6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.6f, 3.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.09f);
            main.startColor = new ParticleSystem.MinMaxGradient(Foam(0.98f, 0.3f), Foam(0.9f, 0.18f));
            main.gravityModifier = 0.02f;
            Cone(ps, cfg.jetAngle * 2f, 0.01f);
            Drag(ps, 3f, 0.15f);
            Grow(ps, new Keyframe(0f, 0.7f), new Keyframe(0.4f, 2.6f), new Keyframe(1f, 4.2f));
            Fade(ps, new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.12f), new GradientAlphaKey(0f, 1f));
            Spin(ps, 0.6f);
            return ps;
        }
    }
}
