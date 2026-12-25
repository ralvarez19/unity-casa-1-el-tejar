using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Casa1
{
    /// <summary>
    /// Controla el asoleamiento real de El Tejar, Ibarra (America/Guayaquil):
    /// Sol direccional con temperatura Kelvin física, Skybox procedural dinámico,
    /// gradiente ambiental, niebla atmosférica, Reflection Probes y luces cálidas interiores/apliques.
    /// </summary>
    public class Casa1SolarSystem : MonoBehaviour
    {
        [Header("Luces y Cielo")]
        public Light sunLight;
        public Material proceduralSkyMaterial;
        public Material warmEmissiveMaterial;
        public Material ledEmissiveMaterial;

        [SerializeField] List<Light> _interiorLights = new List<Light>();
        [SerializeField] List<float> _interiorBaseIntensities = new List<float>();

        public void ClearInteriorLights()
        {
            _interiorLights.Clear();
            _interiorBaseIntensities.Clear();
        }

        public float LastElevationDeg { get; private set; }
        public float LastAzimuthDeg { get; private set; }

        public void RegisterInteriorLight(Light l, float maxIntensity)
        {
            if (l == null) return;
            _interiorLights.Add(l);
            _interiorBaseIntensities.Add(maxIntensity);
        }

        public void UpdateSolar(float localHour, SolarDateId dateId, float northAzimuthDeg)
        {
            Casa1Config.ComputeSolarAngles(localHour, dateId, out float elev, out float az, out float warmth);
            LastElevationDeg = elev;
            LastAzimuthDeg = az;

            if (sunLight != null)
            {
                // En el modelo exportado, la elevación norte corresponde al frente de la casa
                float azRad = (az + northAzimuthDeg) * Mathf.Deg2Rad;
                float elevClamped = Mathf.Max(-6f, elev) * Mathf.Deg2Rad;

                // Dirección desde donde viene la luz (Norte -Z, Este +X, Sur +Z) -> rotación mirando hacia el origen
                Vector3 sunDirFrom = new Vector3(
                    Mathf.Sin(azRad) * Mathf.Cos(elevClamped),
                    Mathf.Sin(elevClamped),
                    -Mathf.Cos(azRad) * Mathf.Cos(elevClamped)
                ).normalized;

                sunLight.transform.rotation = Quaternion.LookRotation(-sunDirFrom, Vector3.up);

                float dayFactor = Mathf.Clamp01((elev + 3f) / 28f);
                float goldenFactor = Mathf.Clamp01(1f - Mathf.Abs(elev - 6f) / 16f);

                sunLight.useColorTemperature = true;
                sunLight.colorTemperature = Mathf.Lerp(2600f, 5900f, Mathf.Clamp01(elev / 38f));
                sunLight.color = Color.Lerp(new Color(1f, 0.82f, 0.64f), Casa1Palette.SunWarmDay, 1f - goldenFactor * 0.6f);
                sunLight.intensity = elev > -1f ? Mathf.Lerp(0.35f, 2.35f, dayFactor) : 0f;
            }

            // Actualizar Skybox procedural + ambiente
            float daySky = Mathf.Clamp01((elev + 4f) / 26f);
            float golden = Mathf.Clamp01(1f - Mathf.Abs(elev - 6f) / 14f);

            if (proceduralSkyMaterial != null)
            {
                if (RenderSettings.skybox != proceduralSkyMaterial)
                {
                    RenderSettings.skybox = proceduralSkyMaterial;
                }
                proceduralSkyMaterial.SetFloat("_AtmosphereThickness", Mathf.Lerp(0.9f, 2.3f, golden));
                proceduralSkyMaterial.SetColor("_SkyTint", Color.Lerp(Casa1Palette.SkyDayTint, Casa1Palette.SkySunsetTint, golden * 0.7f));
                proceduralSkyMaterial.SetColor("_GroundColor", Color.Lerp(new Color(0.10f, 0.12f, 0.16f), new Color(0.30f, 0.33f, 0.27f), daySky));
                proceduralSkyMaterial.SetFloat("_Exposure", Mathf.Lerp(0.22f, 1.20f, daySky));
            }

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.Lerp(new Color(0.18f, 0.24f, 0.38f), new Color(0.58f, 0.70f, 0.86f), daySky);
            RenderSettings.ambientEquatorColor = Color.Lerp(new Color(0.24f, 0.22f, 0.28f), new Color(0.70f, 0.68f, 0.65f), daySky);
            RenderSettings.ambientGroundColor = Color.Lerp(new Color(0.10f, 0.09f, 0.12f), new Color(0.32f, 0.29f, 0.25f), daySky);
            RenderSettings.ambientIntensity = Mathf.Lerp(0.78f, 1.05f, daySky);

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = Mathf.Lerp(0.00095f, 0.00055f, daySky);
            RenderSettings.fogColor = Color.Lerp(new Color(0.16f, 0.18f, 0.24f), new Color(0.76f, 0.84f, 0.92f), daySky);

            // Encendido gradual cálido de luces interiores, apliques de fachada y LEDs
            for (int i = 0; i < _interiorLights.Count; i++)
            {
                if (_interiorLights[i] != null)
                {
                    _interiorLights[i].intensity = _interiorBaseIntensities[i] * Mathf.Lerp(0.15f, 1.35f, warmth);
                }
            }

            float emPower = Mathf.Lerp(0.6f, 4.2f, warmth);
            if (warmEmissiveMaterial != null)
            {
                warmEmissiveMaterial.SetColor("_EmissionColor", Casa1Palette.InteriorWarmLight * emPower);
            }
            if (ledEmissiveMaterial != null)
            {
                ledEmissiveMaterial.SetColor("_EmissionColor", Casa1Palette.InteriorWarmLight * (emPower * 0.85f));
            }
        }
    }
}
