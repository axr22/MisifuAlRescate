using UnityEngine;

namespace MisifuAlRescate.Tools
{
    /// <summary>
    /// Fábrica de partículas en tiempo de ejecución (chispas del sable, humo del tronco,
    /// polvo al aterrizar, destellos de la Ray Gun) con material y textura suave compartidos.
    /// </summary>
    public static class RuntimeVfxFactory
    {
        private static Material _sharedMaterial;

        private static Material SharedMaterial
        {
            get
            {
                if (_sharedMaterial != null) return _sharedMaterial;

                Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                if (shader == null) shader = Shader.Find("Sprites/Default");

                _sharedMaterial = new Material(shader)
                {
                    name = "MAT_RuntimeVfx",
                    mainTexture = ProceduralAssetBuilder.CreateLightHaloTexture()
                };
                return _sharedMaterial;
            }
        }

        /// <summary>Emite una ráfaga única de partículas que se destruye sola.</summary>
        public static ParticleSystem Burst(Vector3 position, Color color, int count, float speed, float size,
            float lifetime, float gravity = 0f, int sortingOrder = 50)
        {
            GameObject go = new GameObject("VFX_Burst");
            go.transform.position = position;

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = ps.main;
            main.duration = Mathf.Max(0.1f, lifetime);
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.6f, lifetime);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.4f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.5f, size);
            main.startColor = color;
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.stopAction = ParticleSystemStopAction.Destroy;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)Mathf.Clamp(count, 1, 200)) });

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.1f;

            ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = ps.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

            ParticleSystem.ColorOverLifetimeModule colorOverLifetime = ps.colorOverLifetime;
            colorOverLifetime.enabled = true;
            Gradient fade = new Gradient();
            fade.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            colorOverLifetime.color = fade;

            ParticleSystemRenderer psRenderer = go.GetComponent<ParticleSystemRenderer>();
            psRenderer.sharedMaterial = SharedMaterial;
            psRenderer.sortingOrder = sortingOrder;

            ps.Play();
            return ps;
        }
    }
}
