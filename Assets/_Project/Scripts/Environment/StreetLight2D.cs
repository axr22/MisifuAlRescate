using System;
using System.Reflection;
using UnityEngine;
using MisifuAlRescate.Tools;

namespace MisifuAlRescate.Environment
{
    /// <summary>
    /// Faro de luz / poste nocturno 2D (clave en el Capítulo 3: Tierra y Libertad, y soporte
    /// de iluminación en los 3 capítulos).
    /// Si URP 2D está instalado, configura automáticamente un componente Light2D real mediante
    /// reflexión segura (sin errores de compilación en Built-in) y siempre renderiza un haz/halo
    /// luminoso visible con parpadeo sutil nocturno.
    /// </summary>
    public class StreetLight2D : MonoBehaviour
    {
        [Header("Iluminación 2D")]
        [SerializeField] private Color lightColor = new Color(1.00f, 0.90f, 0.56f, 1f);
        [SerializeField] private float intensity = 1.6f;
        [SerializeField] private float outerRadius = 7.5f;
        [SerializeField] private bool enableNightFlicker = true;
        [SerializeField] private float flickerAmount = 0.08f;
        [SerializeField] private float flickerSpeed = 6.5f;

        [Header("Haz Visual")]
        [SerializeField] private SpriteRenderer haloRenderer;
        [SerializeField] private float haloScale = 4.2f;
        [SerializeField] private float haloAlpha = 0.38f;

        private Component _urpLight2D;
        private PropertyInfo _urpIntensityProp;
        private float _flickerOffset;

        public void Configure(Color color, float newIntensity, float radius, bool flicker)
        {
            lightColor = color;
            intensity = newIntensity;
            outerRadius = radius;
            enableNightFlicker = flicker;
            ApplySettings();
        }

        private void Awake()
        {
            _flickerOffset = UnityEngine.Random.Range(0f, 100f);
            EnsureHaloVisual();
            TryAttachUrpLight2D();
            ApplySettings();
        }

        private void Update()
        {
            if (!enableNightFlicker) return;

            float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, _flickerOffset);
            float factor = 1f + (noise - 0.5f) * 2f * flickerAmount;

            if (haloRenderer != null)
            {
                Color c = lightColor;
                c.a = Mathf.Clamp01(haloAlpha * factor);
                haloRenderer.color = c;
            }

            if (_urpLight2D != null && _urpIntensityProp != null)
                _urpIntensityProp.SetValue(_urpLight2D, intensity * factor);
        }

        private void EnsureHaloVisual()
        {
            if (haloRenderer == null)
                haloRenderer = GetComponentInChildren<SpriteRenderer>();

            if (haloRenderer == null)
            {
                GameObject halo = new GameObject("LightHalo");
                halo.transform.SetParent(transform, false);
                halo.transform.localPosition = Vector3.zero;
                halo.transform.localScale = Vector3.one * haloScale;
                haloRenderer = halo.AddComponent<SpriteRenderer>();
                haloRenderer.sprite = ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateLightHaloTexture());
                haloRenderer.sortingOrder = 15;
            }
        }

        private void TryAttachUrpLight2D()
        {
            Type light2DType = Type.GetType("UnityEngine.Rendering.Universal.Light2D, Unity.RenderPipelines.Universal.Runtime");
            if (light2DType == null) return;

            _urpLight2D = GetComponent(light2DType);
            if (_urpLight2D == null)
                _urpLight2D = gameObject.AddComponent(light2DType);

            _urpIntensityProp = light2DType.GetProperty("intensity");
            PropertyInfo colorProp = light2DType.GetProperty("color");
            PropertyInfo outerProp = light2DType.GetProperty("pointLightOuterRadius");
            PropertyInfo innerProp = light2DType.GetProperty("pointLightInnerRadius");
            PropertyInfo typeProp = light2DType.GetProperty("lightType");

            if (typeProp != null)
            {
                // Light2D.LightType.Point = 3
                object pointEnum = Enum.ToObject(typeProp.PropertyType, 3);
                typeProp.SetValue(_urpLight2D, pointEnum);
            }
            colorProp?.SetValue(_urpLight2D, lightColor);
            _urpIntensityProp?.SetValue(_urpLight2D, intensity);
            outerProp?.SetValue(_urpLight2D, outerRadius);
            innerProp?.SetValue(_urpLight2D, outerRadius * 0.25f);
        }

        private void ApplySettings()
        {
            if (haloRenderer != null)
            {
                Color c = lightColor;
                c.a = haloAlpha;
                haloRenderer.color = c;
                haloRenderer.transform.localScale = Vector3.one * haloScale;
            }

            if (_urpLight2D != null && _urpIntensityProp != null)
                _urpIntensityProp.SetValue(_urpLight2D, intensity);
        }
    }
}
