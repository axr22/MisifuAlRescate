using UnityEngine;

namespace MisifuAlRescate.Environment
{
    /// <summary>
    /// Sistema ambiental de partículas de polvo y ráfagas de viento para los 3 niveles.
    /// Sigue suavemente a la cámara principal para cubrir todo el recorrido (220-310 u)
    /// con bajo costo de rendimiento y paleta adaptada a cada capítulo.
    /// </summary>
    public class AmbientWeatherParticles : MonoBehaviour
    {
        [SerializeField] private int chapter = 1;

        private Camera _cam;
        private Transform _dustRoot;
        private Transform _windRoot;
        private static Material _softParticleMat;
        private static Material _windStreakMat;

        public void Configure(int chapterNumber)
        {
            chapter = chapterNumber;
        }

        private void Start()
        {
            _cam = Camera.main;
            BuildMaterialsIfNeeded();
            BuildDustLayer();
            BuildWindStreakLayer();
        }

        private void LateUpdate()
        {
            if (_cam == null) _cam = Camera.main;
            if (_cam == null) return;

            Vector3 camPos = _cam.transform.position;
            if (_dustRoot != null)
                _dustRoot.position = new Vector3(camPos.x + 2f, camPos.y + 0.5f, 0f);
            if (_windRoot != null)
                _windRoot.position = new Vector3(camPos.x + 14f, camPos.y + 1f, 0f);
        }

        private void BuildDustLayer()
        {
            GameObject go = new GameObject("VFX_PolvoAmbiental");
            go.transform.SetParent(transform, false);
            _dustRoot = go.transform;

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.playOnAwake = true;
            main.prewarm = true;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 140;
            main.startLifetime = new ParticleSystem.MinMaxCurve(4.5f, 8.0f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.4f, 1.4f);

            Color cA, cB;
            if (chapter == 1)
            {
                // La Cantera: polvo cálido dorado de obra al atardecer
                main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.24f);
                cA = new Color(1f, 0.88f, 0.62f, 0.36f);
                cB = new Color(0.92f, 0.72f, 0.45f, 0.22f);
            }
            else if (chapter == 2)
            {
                // 2 de Agosto: polvo urbano y brisa de callejón
                main.startSize = new ParticleSystem.MinMaxCurve(0.07f, 0.20f);
                cA = new Color(0.84f, 0.90f, 0.94f, 0.30f);
                cB = new Color(0.95f, 0.82f, 0.62f, 0.20f);
            }
            else
            {
                // Tierra y Libertad (Noche): motas nocturnas y destellos cálidos bajo faros
                main.startSize = new ParticleSystem.MinMaxCurve(0.07f, 0.22f);
                cA = new Color(0.75f, 0.85f, 1f, 0.34f);
                cB = new Color(1f, 0.88f, 0.52f, 0.28f);
            }
            main.startColor = new ParticleSystem.MinMaxGradient(cA, cB);

            var emission = ps.emission;
            emission.rateOverTime = chapter == 1 ? 22f : (chapter == 2 ? 18f : 20f);

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(30f, 16f, 0.1f);

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(-2.4f, -0.8f);
            vel.y = new ParticleSystem.MinMaxCurve(-0.35f, 0.45f);
            vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.65f;
            noise.frequency = 0.45f;
            noise.scrollSpeed = 0.35f;

            var colLife = ps.colorOverLifetime;
            colLife.enabled = true;
            Gradient g = new Gradient();
            g.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(1f, 0.78f), new GradientAlphaKey(0f, 1f) }
            );
            colLife.color = g;

            ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
            r.material = _softParticleMat;
            r.sortingOrder = 16;
        }

        private void BuildWindStreakLayer()
        {
            GameObject go = new GameObject("VFX_RafagasViento");
            go.transform.SetParent(transform, false);
            _windRoot = go.transform;

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.playOnAwake = true;
            main.prewarm = true;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 28;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.4f, 2.4f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.1f, 0.3f);
            main.startSize3D = true;
            main.startSizeX = new ParticleSystem.MinMaxCurve(1.8f, 3.8f);
            main.startSizeY = new ParticleSystem.MinMaxCurve(0.05f, 0.10f);
            main.startSizeZ = 1f;

            Color windCol = chapter == 1
                ? new Color(1f, 0.92f, 0.75f, 0.24f)
                : (chapter == 2 ? new Color(0.86f, 0.92f, 0.98f, 0.22f) : new Color(0.68f, 0.78f, 1f, 0.20f));
            main.startColor = windCol;

            var emission = ps.emission;
            emission.rateOverTime = chapter == 1 ? 4.5f : (chapter == 2 ? 4.0f : 3.5f);

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(4f, 14f, 0.1f);

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(-15f, -9.5f);
            vel.y = new ParticleSystem.MinMaxCurve(-0.8f, 0.4f);
            vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            var colLife = ps.colorOverLifetime;
            colLife.enabled = true;
            Gradient g = new Gradient();
            g.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.25f), new GradientAlphaKey(0.8f, 0.75f), new GradientAlphaKey(0f, 1f) }
            );
            colLife.color = g;

            ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
            r.material = _windStreakMat;
            r.sortingOrder = 17;
        }

        private static void BuildMaterialsIfNeeded()
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null) return;

            if (_softParticleMat == null)
            {
                const int s = 32;
                Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
                tex.wrapMode = TextureWrapMode.Clamp;
                float half = (s - 1) * 0.5f;
                for (int y = 0; y < s; y++)
                {
                    for (int x = 0; x < s; x++)
                    {
                        float d = Vector2.Distance(new Vector2(x, y), new Vector2(half, half)) / half;
                        float a = Mathf.Clamp01(1f - d);
                        a = a * a;
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                    }
                }
                tex.Apply();
                _softParticleMat = new Material(shader) { mainTexture = tex };
            }

            if (_windStreakMat == null)
            {
                const int w = 64, h = 16;
                Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                tex.wrapMode = TextureWrapMode.Clamp;
                for (int y = 0; y < h; y++)
                {
                    float ny = Mathf.Abs((y - (h - 1) * 0.5f) / ((h - 1) * 0.5f));
                    float ay = Mathf.Clamp01(1f - ny);
                    for (int x = 0; x < w; x++)
                    {
                        float nx = Mathf.Abs((x - (w - 1) * 0.5f) / ((w - 1) * 0.5f));
                        float ax = Mathf.Clamp01(1f - nx);
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, ax * ax * ay * ay));
                    }
                }
                tex.Apply();
                _windStreakMat = new Material(shader) { mainTexture = tex };
            }
        }
    }
}
