using System;
using UnityEngine;

namespace Casa1
{
    public enum LayerId
    {
        Entorno,
        Jardineria,
        Fachada,
        Mobiliario,
        Muros,
        Estructura,
        Cimentacion,
        Instalaciones
    }

    public enum FloorFilter
    {
        Completa,
        Cubierta,
        PlantaAlta,
        PlantaBaja
    }

    public enum MepFilter
    {
        Todas,
        AguaFria,
        AguaCaliente,
        Desague,
        Electricidad,
        Datos
    }

    public enum SolarDateId
    {
        Mar21,
        Jun21,
        Dic21
    }

    public enum ClipMode
    {
        None,
        Longitudinal,
        Transversal,
        Horizontal
    }

    public enum CameraPresetId
    {
        General,
        Sala,
        Cocina,
        Master,
        Patio,
        Terraza,
        Atardecer,
        NivelPB,
        NivelPA,
        NivelCubierta
    }

    [Serializable]
    public struct CameraPresetData
    {
        public CameraPresetId id;
        public string label;
        public Vector3 blenderPosition;
        public Vector3 blenderTarget;
        public FloorFilter compatibleFloor;
    }

    [Serializable]
    public struct TourStopData
    {
        public string title;
        public string subtitle;
        public CameraPresetId preset;
        public FloorFilter floor;
        public float solarHour;
        public float durationSec;
    }

    [Serializable]
    public struct ConstructionStageInfo
    {
        public int stageIndex;
        public string label;
        public string description;
        public float startPct;
        public float endPct;
    }

    public static class Casa1Config
    {
        public const string ProjectName = "Casa 1";
        public const string LocationName = "El Tejar, Ibarra";
        public const float LandAreaM2 = 288.55f;
        public const float BuiltAreaTotalM2 = 171.69f;
        public const float FrontageM = 12.66f;
        public const float DepthApproxM = 22.80f;

        // Coordenadas convertidas desde certificado municipal (UTM 17S 821506.83 / 10036232.67)
        public const double Latitude = 0.327389;
        public const double Longitude = -78.111884;
        public const int UtcOffsetHours = -5; // America/Guayaquil

        // Centro de referencia aplicado al exportar Casa1.fbx desde Blender (root.location = (-6.22, -5.5, 0))
        public static readonly Vector3 BlenderRootOffset = new Vector3(-6.22f, -5.5f, 0f);

        // Datos comerciales de borrador (textos.json) — ocultos hasta confirmación
        public const bool ShowCommercialPrices = false;
        public const string PrecioObraGris = "USD 125.000";
        public const string PrecioTerminada = "USD 130.000";
        public const string CtaLabel = "Agenda tu visita";
        public const string Telefono = "";
        public const string StartPinUrl = "https://maps.app.goo.gl/XiNyicGvzGjrvnXq9";
        public const string SitePinUrl = "https://maps.app.goo.gl/bR9zn7N7nwR7AUAA6";

        /// <summary>
        /// Convierte una coordenada de Blender (casa1.py: X lateral, Y fondo, Z altura)
        /// al espacio de mundo de Unity (Y arriba, frente hacia -Z / +Z según FBX).
        /// En Blender exportado con axis_forward='-Z', axis_up='Y', (bx, by, bz) -> (-bx? No: Blender X->X, Y->-Z, Z->Y? Wait:
        /// verificaremos con los bounds reales de Casa1.fbx en Unity!).
        /// En Blender FBX exporter default axis_forward='-Z', axis_up='Y':
        /// Unity X = -(Blender X + offset.x) o +(Blender X + offset.x)? Depende de handedness FBX.
        /// </summary>
        public static Vector3 BlenderToUnity(float bx, float by, float bz)
        {
            // Cuando Casa1 se instancia con posición (-4.5, 0, -4.5) y rotación (-90, 180, 0),
            // cada vértice (-bx, by, bz) se ubica en (+bx - 4.5, bz, +by - 4.5).
            return new Vector3(bx - 4.5f, bz, by - 4.5f);
        }

        public static readonly ConstructionStageInfo[] Stages =
        {
            new ConstructionStageInfo { stageIndex = 0, label = "Terreno inicial", description = "Lote en El Tejar, acera, calle adoquinada y entorno.", startPct = 0f, endPct = 5f },
            new ConstructionStageInfo { stageIndex = 1, label = "Preparación y cimentación", description = "Cimientos y contrapiso (+0,20 m) visibles antes de los muros.", startPct = 5f, endPct = 24f },
            new ConstructionStageInfo { stageIndex = 2, label = "Estructura PB y escaleras", description = "Columnas de planta baja y gradas del primer tramo.", startPct = 24f, endPct = 40f },
            new ConstructionStageInfo { stageIndex = 3, label = "Mampostería planta baja", description = "Muros de bloque en PB, nichos, baño social y dormitorio posterior.", startPct = 40f, endPct = 55f },
            new ConstructionStageInfo { stageIndex = 4, label = "Losa y segunda planta", description = "Losa de entrepiso (+2,90 m), columnas PA, muros PA y cubierta (+5,60 m).", startPct = 55f, endPct = 74f },
            new ConstructionStageInfo { stageIndex = 5, label = "Fachada, ventanales y acabados", description = "Aluminio negro, corrediza posterior (2,13×2,21 m), balcón, remates y jardinera (≤20 cm).", startPct = 74f, endPct = 88f },
            new ConstructionStageInfo { stageIndex = 6, label = "Jardinería y mobiliario", description = "Cerramiento, losetas, vegetación exterior y mobiliario completo.", startPct = 88f, endPct = 100f },
        };

        public static readonly CameraPresetData[] Presets =
        {
            new CameraPresetData { id = CameraPresetId.General, label = "Vista general", blenderPosition = new Vector3(17.5f, -14.2f, 6.2f), blenderTarget = new Vector3(5.2f, 3.6f, 2.5f), compatibleFloor = FloorFilter.Completa },
            new CameraPresetData { id = CameraPresetId.Sala, label = "Entrar a la sala", blenderPosition = new Vector3(4.25f, 4.10f, 1.58f), blenderTarget = new Vector3(5.65f, 1.25f, 1.15f), compatibleFloor = FloorFilter.PlantaBaja },
            new CameraPresetData { id = CameraPresetId.Cocina, label = "Cocina y comedor", blenderPosition = new Vector3(5.30f, 3.80f, 1.65f), blenderTarget = new Vector3(2.10f, 6.45f, 1.15f), compatibleFloor = FloorFilter.PlantaBaja },
            new CameraPresetData { id = CameraPresetId.Master, label = "Dormitorio máster", blenderPosition = new Vector3(3.95f, -0.95f, 4.35f), blenderTarget = new Vector3(6.40f, 0.85f, 3.85f), compatibleFloor = FloorFilter.PlantaAlta },
            new CameraPresetData { id = CameraPresetId.Patio, label = "Patio / Picnic", blenderPosition = new Vector3(11.6f, 17.8f, 3.6f), blenderTarget = new Vector3(2.8f, 15.2f, 1.4f), compatibleFloor = FloorFilter.Completa },
            new CameraPresetData { id = CameraPresetId.Terraza, label = "Terraza", blenderPosition = new Vector3(1.15f, -0.35f, 7.25f), blenderTarget = new Vector3(5.05f, 2.35f, 6.10f), compatibleFloor = FloorFilter.Cubierta },
            new CameraPresetData { id = CameraPresetId.Atardecer, label = "Fachada atardecer", blenderPosition = new Vector3(16.2f, -13.6f, 4.1f), blenderTarget = new Vector3(4.8f, 1.8f, 2.4f), compatibleFloor = FloorFilter.Completa },
            new CameraPresetData { id = CameraPresetId.NivelPB, label = "Planta Baja", blenderPosition = new Vector3(12.0f, -6.2f, 15.5f), blenderTarget = new Vector3(4.6f, 6.0f, 0.9f), compatibleFloor = FloorFilter.PlantaBaja },
            new CameraPresetData { id = CameraPresetId.NivelPA, label = "Planta Alta", blenderPosition = new Vector3(11.8f, -6.8f, 15.0f), blenderTarget = new Vector3(4.2f, 3.8f, 3.6f), compatibleFloor = FloorFilter.PlantaAlta },
            new CameraPresetData { id = CameraPresetId.NivelCubierta, label = "Cubierta", blenderPosition = new Vector3(12.8f, -7.6f, 15.5f), blenderTarget = new Vector3(4.2f, 4.0f, 6.0f), compatibleFloor = FloorFilter.Cubierta },
        };

        public static readonly TourStopData[] TourStops =
        {
            new TourStopData { title = "Fachada principal y accesos", subtitle = "Volúmenes contemporáneos, balcón frontal y estacionamiento descubierto.", preset = CameraPresetId.General, floor = FloorFilter.Completa, solarHour = 10.5f, durationSec = 5.2f },
            new TourStopData { title = "Sala iluminada y nichos LED", subtitle = "Cielo raso con luz indirecta, panel microcemento y ventanal frontal.", preset = CameraPresetId.Sala, floor = FloorFilter.PlantaBaja, solarHour = 11.2f, durationSec = 5.0f },
            new TourStopData { title = "Cocina con isla y comedor", subtitle = "Desayunador de cuarzo, torre de hornos y salida directa al patio.", preset = CameraPresetId.Cocina, floor = FloorFilter.PlantaBaja, solarHour = 12.0f, durationSec = 5.0f },
            new TourStopData { title = "Planta alta y dormitorio máster", subtitle = "Suite con balcón de vidrio templado, dos dormitorios y corrediza trasera.", preset = CameraPresetId.Master, floor = FloorFilter.PlantaAlta, solarHour = 15.0f, durationSec = 5.2f },
            new TourStopData { title = "Terraza accesible y jardinera", subtitle = "Cubierta +5,60 m con jardinera frontal (≤ 20 cm) y vista panorámica.", preset = CameraPresetId.Terraza, floor = FloorFilter.Cubierta, solarHour = 16.5f, durationSec = 5.2f },
            new TourStopData { title = "Atardecer arquitectónico", subtitle = "Iluminación cálida de apliques, nichos y cierre de preventa.", preset = CameraPresetId.Atardecer, floor = FloorFilter.Completa, solarHour = 18.25f, durationSec = 6.0f },
        };

        public static int GetDayOfYear(SolarDateId date)
        {
            return date switch
            {
                SolarDateId.Mar21 => 80,
                SolarDateId.Jun21 => 172,
                SolarDateId.Dic21 => 355,
                _ => 80,
            };
        }

        public static void ComputeSolarAngles(float localHour, SolarDateId dateId, out float elevationDeg, out float azimuthDeg, out float interiorWarmth)
        {
            int n = GetDayOfYear(dateId);
            double b = (2.0 * Math.PI / 365.0) * (n - 81);
            double eotMin = 9.87 * Math.Sin(2 * b) - 7.53 * Math.Cos(b) - 1.5 * Math.Sin(b);
            double lstm = 15.0 * UtcOffsetHours;
            double tcMin = 4.0 * (Longitude - lstm) + eotMin;
            double lst = localHour + tcMin / 60.0;
            double hraDeg = 15.0 * (lst - 12.0);

            double declRad = 23.45 * Math.Sin(b) * Mathf.Deg2Rad;
            double latRad = Latitude * Mathf.Deg2Rad;
            double hraRad = hraDeg * Mathf.Deg2Rad;

            double sinElev = Math.Sin(latRad) * Math.Sin(declRad) + Math.Cos(latRad) * Math.Cos(declRad) * Math.Cos(hraRad);
            double elevRad = Math.Asin(Math.Max(-1.0, Math.Min(1.0, sinElev)));
            elevationDeg = (float)(elevRad * Mathf.Rad2Deg);

            double cosAz = (Math.Sin(declRad) - Math.Sin(latRad) * Math.Sin(elevRad)) / Math.Max(1e-5, Math.Cos(latRad) * Math.Cos(elevRad));
            double az = Math.Acos(Math.Max(-1.0, Math.Min(1.0, cosAz))) * Mathf.Rad2Deg;
            if (hraDeg > 0) az = 360.0 - az;
            azimuthDeg = (float)az;

            interiorWarmth = elevationDeg < 22f ? Mathf.Clamp01((22f - elevationDeg) / 24f) : 0f;
        }
    }
}
