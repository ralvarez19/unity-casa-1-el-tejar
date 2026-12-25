using UnityEngine;

namespace Casa1
{
    /// <summary>
    /// Estado central del Simulador 3D de Casa 1 en Unity 6 URP.
    /// Coordina modelo FBX, iluminación solar de Ibarra, cámara Cinemachine, tour y HUD.
    /// </summary>
    public class Casa1AppController : MonoBehaviour
    {
        [Header("Subsistemas")]
        public Casa1ModelController modelController;
        public Casa1SolarSystem solarSystem;
        public Casa1CameraRig cameraRig;
        public Casa1TourDirector tourDirector;
        public Casa1HudController hudController;

        // Estado actual
        public float ConstructionPct { get; private set; } = 100f;
        public bool IsPlayingBuild { get; private set; }
        public FloorFilter CurrentFloor { get; private set; } = FloorFilter.Completa;
        public bool XrayMode { get; private set; }
        public MepFilter CurrentMepFilter { get; private set; } = MepFilter.Todas;
        public float SolarHour { get; private set; } = 10.5f;
        public SolarDateId SolarDate { get; private set; } = SolarDateId.Mar21;
        public float NorthAzimuthDeg { get; private set; }
        public ClipMode CurrentClipMode { get; private set; } = ClipMode.None;
        public float ClipOffset { get; private set; }

        void Start()
        {
            modelController?.Initialize();
            cameraRig?.InitializeImmediate(CameraPresetId.General);

            if (cameraRig != null)
            {
                cameraRig.OnUserTakeover += () =>
                {
                    tourDirector?.PauseFromUserTakeover();
                    hudController?.RefreshUi();
                };
            }

            if (tourDirector != null)
            {
                tourDirector.OnStepChanged += (stop, _) =>
                {
                    CurrentFloor = stop.floor;
                    SolarHour = stop.solarHour;
                    ApplyAll();
                    cameraRig?.TransitionToPreset(stop.preset, 1.25f);
                    hudController?.RefreshUi();
                };
                tourDirector.OnTourCompleted += () => hudController?.RefreshUi();
                tourDirector.OnTourStopped += () => hudController?.RefreshUi();
            }

            ApplyAll();
            hudController?.RefreshUi();
        }

        void Update()
        {
            if (IsPlayingBuild)
            {
                ConstructionPct += Time.unscaledDeltaTime * 11.5f;
                if (ConstructionPct >= 100f)
                {
                    ConstructionPct = 100f;
                    IsPlayingBuild = false;
                }
                ApplyAll();
                hudController?.RefreshUi();
            }
        }

        public void SetConstructionPct(float pct)
        {
            IsPlayingBuild = false;
            ConstructionPct = Mathf.Clamp(pct, 0f, 100f);
            ApplyAll();
            hudController?.RefreshUi();
        }

        public void TogglePlayBuild()
        {
            tourDirector?.StopTour();
            if (!IsPlayingBuild && ConstructionPct >= 99.5f)
            {
                ConstructionPct = 0f;
            }
            IsPlayingBuild = !IsPlayingBuild;
            ApplyAll();
            hudController?.RefreshUi();
        }

        public void ToggleLayer(LayerId id)
        {
            if (modelController == null) return;
            modelController.SetLayerVisible(id, !modelController.GetLayerVisible(id));
            ApplyAll();
            hudController?.RefreshUi();
        }

        public void ResetLayers()
        {
            modelController?.ResetAllLayers();
            ApplyAll();
            hudController?.RefreshUi();
        }

        public void SelectFloor(FloorFilter floor)
        {
            tourDirector?.StopTour();
            CurrentFloor = floor;
            var preset = floor switch
            {
                FloorFilter.PlantaBaja => CameraPresetId.NivelPB,
                FloorFilter.PlantaAlta => CameraPresetId.NivelPA,
                FloorFilter.Cubierta => CameraPresetId.NivelCubierta,
                _ => CameraPresetId.General,
            };
            ApplyAll();
            cameraRig?.TransitionToPreset(preset);
            hudController?.RefreshUi();
        }

        public void SelectPreset(CameraPresetId preset)
        {
            tourDirector?.StopTour();
            foreach (var p in Casa1Config.Presets)
            {
                if (p.id == preset)
                {
                    CurrentFloor = p.compatibleFloor;
                    break;
                }
            }
            ApplyAll();
            cameraRig?.TransitionToPreset(preset);
            hudController?.RefreshUi();
        }

        public void SetXrayMode(bool enabled)
        {
            XrayMode = enabled;
            ApplyAll();
            hudController?.RefreshUi();
        }

        public void SelectMepFilter(MepFilter filter)
        {
            XrayMode = true;
            CurrentMepFilter = filter;
            ApplyAll();
            hudController?.RefreshUi();
        }

        public void SetSolarHour(float hour)
        {
            SolarHour = Mathf.Clamp(hour, 6f, 20.5f);
            ApplyAll();
            hudController?.RefreshUi();
        }

        public void SetSolarDate(SolarDateId date)
        {
            SolarDate = date;
            ApplyAll();
            hudController?.RefreshUi();
        }

        public void SetNorthAzimuth(float deg)
        {
            NorthAzimuthDeg = Mathf.Clamp(deg, -180f, 180f);
            ApplyAll();
            hudController?.RefreshUi();
        }

        public void SelectClipMode(ClipMode mode)
        {
            CurrentClipMode = mode;
            if (modelController != null && mode != ClipMode.None)
            {
                Bounds b = modelController.HouseBounds;
                ClipOffset = mode switch
                {
                    ClipMode.Longitudinal => b.center.x,
                    ClipMode.Transversal => b.center.z,
                    ClipMode.Horizontal => 3.4f,
                    _ => 0f,
                };
            }
            ApplyAll();
            hudController?.RefreshUi();
        }

        public void SetClipOffset(float offset)
        {
            ClipOffset = offset;
            ApplyAll();
            hudController?.RefreshUi();
        }

        public void StartGuidedTour()
        {
            ConstructionPct = 100f;
            IsPlayingBuild = false;
            XrayMode = false;
            CurrentClipMode = ClipMode.None;
            modelController?.ResetAllLayers();
            tourDirector?.StartTour();
            ApplyAll();
            hudController?.RefreshUi();
        }

        public void ToggleWalkMode()
        {
            if (cameraRig == null) return;
            tourDirector?.StopTour();
            bool next = !cameraRig.WalkMode;
            if (next)
            {
                CurrentFloor = FloorFilter.Completa;
                ConstructionPct = 100f;
                XrayMode = false;
                CurrentClipMode = ClipMode.None;
                ApplyAll();
            }
            cameraRig.SetWalkMode(next);
            hudController?.RefreshUi();
        }

        public void ApplyAll()
        {
            solarSystem?.UpdateSolar(SolarHour, SolarDate, NorthAzimuthDeg);
            modelController?.ApplyCompositeState(
                ConstructionPct,
                CurrentFloor,
                XrayMode,
                CurrentMepFilter,
                CurrentClipMode,
                ClipOffset
            );
        }
    }
}
