using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Casa1
{
    /// <summary>
    /// Controlador de la interfaz UI Toolkit de Casa 1 en español:
    /// 6 pestañas inferiores, HUD superior, Tour guiado, Modo Caminar y Cómo llegar.
    /// </summary>
    public class Casa1HudController : MonoBehaviour
    {
        public UIDocument uiDocument;
        public Casa1AppController app;
        public bool showTouchControlsOnDesktop;

        public VisualElement Root { get; private set; }
        public int ActiveTabIndex { get; private set; }

        VisualElement _safeArea;
        VisualElement[] _tabBodies;
        Button[] _tabButtons;

        Label _modeBadge;
        Label _navStatusPill;
        Button _btnWalk;
        Button _btnExitXrayTop;

        VisualElement _tourBanner;
        Label _tourBadge;
        Label _tourStateLabel;
        Label _tourTitle;
        Label _tourSubtitle;
        Button _btnTourPause;
        Button _btnTourExit;
        Button _btnTourRepeat;

        VisualElement _walkPad;
        VisualElement _howToGetModal;

        // Tab Construcción
        Button _btnPlayBuild;
        Slider _sliderBuild;
        Label _labelBuildPct;
        Label _labelBuildStage;

        // Tab Capas
        readonly Dictionary<LayerId, Button> _layerButtons = new Dictionary<LayerId, Button>();

        // Tab Plantas
        readonly Dictionary<FloorFilter, Button> _floorButtons = new Dictionary<FloorFilter, Button>();

        // Tab Instalaciones
        readonly Dictionary<MepFilter, Button> _mepButtons = new Dictionary<MepFilter, Button>();
        Button _btnToggleXray;
        Label _labelMepInfo;

        // Tab Asoleamiento
        Slider _sliderSolarHour;
        Label _labelSolarHour;
        Label _labelSolarAngles;
        Slider _sliderNorthAzimuth;
        Label _labelNorthAzimuth;
        readonly Dictionary<SolarDateId, Button> _dateButtons = new Dictionary<SolarDateId, Button>();

        // Tab Cortes
        readonly Dictionary<ClipMode, Button> _clipButtons = new Dictionary<ClipMode, Button>();
        VisualElement _clipSliderRow;
        Slider _sliderClipOffset;
        Label _labelClipOffset;

        bool _suppressCallbacks;
        Rect _lastSafeArea;

        void OnEnable()
        {
            if (uiDocument == null) uiDocument = GetComponent<UIDocument>();
            if (uiDocument == null) return;
            Root = uiDocument.rootVisualElement;
            if (Root == null) return;

            BindElements();
            ApplySafeArea(Screen.safeArea);
            SelectTab(0);
            RefreshUi();
        }

        void Update()
        {
            if (Screen.safeArea != _lastSafeArea)
            {
                ApplySafeArea(Screen.safeArea);
            }
        }

        public void ApplySafeArea(Rect safeArea)
        {
            _lastSafeArea = safeArea;
            if (_safeArea == null || Screen.width <= 0 || Screen.height <= 0) return;
            float left = safeArea.xMin;
            float right = Screen.width - safeArea.xMax;
            float bottom = safeArea.yMin;
            float top = Screen.height - safeArea.yMax;
            _safeArea.style.paddingLeft = Mathf.Max(14f, left);
            _safeArea.style.paddingRight = Mathf.Max(14f, right);
            _safeArea.style.paddingTop = Mathf.Max(12f, top);
            _safeArea.style.paddingBottom = Mathf.Max(12f, bottom);
        }

        public bool IsPointerOverUi(Vector2 screenPosition)
        {
            if (Root == null || Root.panel == null) return false;
            // UI Toolkit usa Y desde arriba hacia abajo
            Vector2 panelPos = new Vector2(screenPosition.x, Screen.height - screenPosition.y);
            panelPos = RuntimePanelUtils.ScreenToPanel(Root.panel, panelPos);
            var picked = Root.panel.Pick(panelPos);
            return picked != null && picked != Root && picked != _safeArea;
        }

        void BindElements()
        {
            _safeArea = Root.Q<VisualElement>("SafeArea");
            _modeBadge = Root.Q<Label>("ModeBadge");
            _navStatusPill = Root.Q<Label>("NavStatusPill");
            _btnWalk = Root.Q<Button>("BtnWalk");
            _btnExitXrayTop = Root.Q<Button>("BtnExitXrayTop");

            Root.Q<Button>("BtnTour").clicked += () => app?.StartGuidedTour();
            Root.Q<Button>("BtnBuildTour").clicked += () => app?.StartGuidedTour();
            _btnWalk.clicked += () => app?.ToggleWalkMode();
            Root.Q<Button>("BtnHowToGet").clicked += () => _howToGetModal?.RemoveFromClassList("hidden");
            Root.Q<Button>("BtnCloseHowToGet").clicked += () => _howToGetModal?.AddToClassList("hidden");
            Root.Q<Button>("BtnOpenStartPin").clicked += () => Application.OpenURL(Casa1Config.StartPinUrl);
            Root.Q<Button>("BtnOpenSitePin").clicked += () => Application.OpenURL(Casa1Config.SitePinUrl);
            _btnExitXrayTop.clicked += () => app?.SetXrayMode(false);

            _tourBanner = Root.Q<VisualElement>("TourBanner");
            _tourBadge = Root.Q<Label>("TourBadge");
            _tourStateLabel = Root.Q<Label>("TourStateLabel");
            _tourTitle = Root.Q<Label>("TourTitle");
            _tourSubtitle = Root.Q<Label>("TourSubtitle");
            _btnTourPause = Root.Q<Button>("BtnTourPause");
            _btnTourExit = Root.Q<Button>("BtnTourExit");
            _btnTourRepeat = Root.Q<Button>("BtnTourRepeat");
            _btnTourPause.clicked += () => { app?.tourDirector?.TogglePause(); RefreshUi(); };
            _btnTourExit.clicked += () => { app?.tourDirector?.StopTour(); RefreshUi(); };
            _btnTourRepeat.clicked += () => app?.StartGuidedTour();

            _walkPad = Root.Q<VisualElement>("WalkTouchPad");
            _howToGetModal = Root.Q<VisualElement>("HowToGetModal");

            WireWalkButton("BtnWalkFwd", new Vector2(0f, 1f));
            WireWalkButton("BtnWalkBack", new Vector2(0f, -1f));
            WireWalkButton("BtnWalkLeft", new Vector2(-1f, 0f));
            WireWalkButton("BtnWalkRight", new Vector2(1f, 0f));
            Root.Q<Button>("BtnWalkUp").clicked += () => app?.cameraRig?.StepWalkAltitude(2.7f);
            Root.Q<Button>("BtnWalkDown").clicked += () => app?.cameraRig?.StepWalkAltitude(-2.7f);

            // 6 pestañas
            _tabBodies = new[]
            {
                Root.Q<VisualElement>("TabBodyConstruccion"),
                Root.Q<VisualElement>("TabBodyCapas"),
                Root.Q<VisualElement>("TabBodyPlantas"),
                Root.Q<VisualElement>("TabBodyInstalaciones"),
                Root.Q<VisualElement>("TabBodyAsoleamiento"),
                Root.Q<VisualElement>("TabBodyCortes"),
            };
            _tabButtons = new[]
            {
                Root.Q<Button>("TabConstruccion"),
                Root.Q<Button>("TabCapas"),
                Root.Q<Button>("TabPlantas"),
                Root.Q<Button>("TabInstalaciones"),
                Root.Q<Button>("TabAsoleamiento"),
                Root.Q<Button>("TabCortes"),
            };
            for (int i = 0; i < _tabButtons.Length; i++)
            {
                int idx = i;
                _tabButtons[i].clicked += () => SelectTab(idx);
            }

            // Tab 1: Construcción
            _btnPlayBuild = Root.Q<Button>("BtnPlayBuild");
            _sliderBuild = Root.Q<Slider>("SliderBuild");
            _labelBuildPct = Root.Q<Label>("LabelBuildPct");
            _labelBuildStage = Root.Q<Label>("LabelBuildStage");
            _btnPlayBuild.clicked += () => app?.TogglePlayBuild();
            _sliderBuild.RegisterValueChangedCallback(evt =>
            {
                if (_suppressCallbacks) return;
                app?.SetConstructionPct(evt.newValue);
            });

            // Tab 2: Capas
            BindLayerBtn("LayerEntorno", LayerId.Entorno);
            BindLayerBtn("LayerJardineria", LayerId.Jardineria);
            BindLayerBtn("LayerFachada", LayerId.Fachada);
            BindLayerBtn("LayerMobiliario", LayerId.Mobiliario);
            BindLayerBtn("LayerMuros", LayerId.Muros);
            BindLayerBtn("LayerEstructura", LayerId.Estructura);
            BindLayerBtn("LayerCimentacion", LayerId.Cimentacion);
            BindLayerBtn("LayerInstalaciones", LayerId.Instalaciones);
            Root.Q<Button>("BtnResetLayers").clicked += () => app?.ResetLayers();

            // Tab 3: Plantas + Cámaras rápidas
            BindFloorBtn("FloorCompleta", FloorFilter.Completa);
            BindFloorBtn("FloorCubierta", FloorFilter.Cubierta);
            BindFloorBtn("FloorPA", FloorFilter.PlantaAlta);
            BindFloorBtn("FloorPB", FloorFilter.PlantaBaja);
            Root.Q<Button>("CamSala").clicked += () => app?.SelectPreset(CameraPresetId.Sala);
            Root.Q<Button>("CamCocina").clicked += () => app?.SelectPreset(CameraPresetId.Cocina);
            Root.Q<Button>("CamMaster").clicked += () => app?.SelectPreset(CameraPresetId.Master);
            Root.Q<Button>("CamPatio").clicked += () => app?.SelectPreset(CameraPresetId.Patio);
            Root.Q<Button>("CamTerraza").clicked += () => app?.SelectPreset(CameraPresetId.Terraza);
            Root.Q<Button>("CamGeneral").clicked += () => app?.SelectPreset(CameraPresetId.General);

            // Tab 4: Instalaciones
            BindMepBtn("MepTodas", MepFilter.Todas);
            BindMepBtn("MepAguaFria", MepFilter.AguaFria);
            BindMepBtn("MepAguaCaliente", MepFilter.AguaCaliente);
            BindMepBtn("MepDesague", MepFilter.Desague);
            BindMepBtn("MepElectricidad", MepFilter.Electricidad);
            BindMepBtn("MepDatos", MepFilter.Datos);
            _btnToggleXray = Root.Q<Button>("BtnToggleXray");
            _labelMepInfo = Root.Q<Label>("LabelMepInfo");
            _btnToggleXray.clicked += () => app?.SetXrayMode(!app.XrayMode);

            // Tab 5: Asoleamiento
            _sliderSolarHour = Root.Q<Slider>("SliderSolarHour");
            _labelSolarHour = Root.Q<Label>("LabelSolarHour");
            _labelSolarAngles = Root.Q<Label>("LabelSolarAngles");
            _sliderNorthAzimuth = Root.Q<Slider>("SliderNorthAzimuth");
            _labelNorthAzimuth = Root.Q<Label>("LabelNorthAzimuth");
            _sliderSolarHour.RegisterValueChangedCallback(evt =>
            {
                if (_suppressCallbacks) return;
                app?.SetSolarHour(evt.newValue);
            });
            _sliderNorthAzimuth.RegisterValueChangedCallback(evt =>
            {
                if (_suppressCallbacks) return;
                app?.SetNorthAzimuth(evt.newValue);
            });
            BindDateBtn("DateMar21", SolarDateId.Mar21);
            BindDateBtn("DateJun21", SolarDateId.Jun21);
            BindDateBtn("DateDic21", SolarDateId.Dic21);

            // Tab 6: Cortes
            BindClipBtn("ClipNone", ClipMode.None);
            BindClipBtn("ClipLongitudinal", ClipMode.Longitudinal);
            BindClipBtn("ClipTransversal", ClipMode.Transversal);
            BindClipBtn("ClipHorizontal", ClipMode.Horizontal);
            _clipSliderRow = Root.Q<VisualElement>("ClipSliderRow");
            _sliderClipOffset = Root.Q<Slider>("SliderClipOffset");
            _labelClipOffset = Root.Q<Label>("LabelClipOffset");
            _sliderClipOffset.RegisterValueChangedCallback(evt =>
            {
                if (_suppressCallbacks) return;
                app?.SetClipOffset(evt.newValue);
            });
        }

        void WireWalkButton(string btnName, Vector2 dir)
        {
            var btn = Root.Q<Button>(btnName);
            if (btn == null) return;
            btn.RegisterCallback<PointerDownEvent>(_ => { if (app?.cameraRig != null) app.cameraRig.TouchMoveInput = dir; });
            btn.RegisterCallback<PointerUpEvent>(_ => { if (app?.cameraRig != null) app.cameraRig.TouchMoveInput = Vector2.zero; });
            btn.RegisterCallback<PointerLeaveEvent>(_ => { if (app?.cameraRig != null) app.cameraRig.TouchMoveInput = Vector2.zero; });
        }

        void BindLayerBtn(string name, LayerId id)
        {
            var b = Root.Q<Button>(name);
            _layerButtons[id] = b;
            b.clicked += () => app?.ToggleLayer(id);
        }

        void BindFloorBtn(string name, FloorFilter f)
        {
            var b = Root.Q<Button>(name);
            _floorButtons[f] = b;
            b.clicked += () => app?.SelectFloor(f);
        }

        void BindMepBtn(string name, MepFilter m)
        {
            var b = Root.Q<Button>(name);
            _mepButtons[m] = b;
            b.clicked += () => app?.SelectMepFilter(m);
        }

        void BindDateBtn(string name, SolarDateId d)
        {
            var b = Root.Q<Button>(name);
            _dateButtons[d] = b;
            b.clicked += () => app?.SetSolarDate(d);
        }

        void BindClipBtn(string name, ClipMode c)
        {
            var b = Root.Q<Button>(name);
            _clipButtons[c] = b;
            b.clicked += () => app?.SelectClipMode(c);
        }

        public void SelectTab(int index)
        {
            ActiveTabIndex = Mathf.Clamp(index, 0, 5);
            for (int i = 0; i < _tabBodies.Length; i++)
            {
                if (i == ActiveTabIndex)
                {
                    _tabBodies[i]?.RemoveFromClassList("hidden");
                    _tabButtons[i]?.AddToClassList("tab-btn-active");
                }
                else
                {
                    _tabBodies[i]?.AddToClassList("hidden");
                    _tabButtons[i]?.RemoveFromClassList("tab-btn-active");
                }
            }
            if (ActiveTabIndex == 3 && app != null && !app.XrayMode)
            {
                app.SetXrayMode(true);
            }
            RefreshUi();
        }

        public void RefreshUi()
        {
            if (Root == null || app == null) return;
            _suppressCallbacks = true;

            // Badge y navegación
            bool isSim = app.ConstructionPct < 99.5f;
            _modeBadge.text = isSim ? "Simulación constructiva" : "Proyección 3D · Unity URP";
            _modeBadge.EnableInClassList("badge-blue", !isSim);

            bool walk = app.cameraRig != null && app.cameraRig.WalkMode;
            _btnWalk.text = walk ? "Salir de caminar" : "Caminar dentro";
            _btnWalk.EnableInClassList("btn-active", walk);
            _navStatusPill.text = walk
                ? "Modo caminar (1,65 m) · WASD / Arrastra para mirar"
                : "Vista: Órbita 3D (arrastra para girar · rueda zoom)";

            if (walk && (Application.isMobilePlatform || showTouchControlsOnDesktop))
                _walkPad?.RemoveFromClassList("hidden");
            else
                _walkPad?.AddToClassList("hidden");

            _btnExitXrayTop?.EnableInClassList("hidden", !app.XrayMode);

            // Tour banner
            var td = app.tourDirector;
            if (td != null && (td.IsActive || td.IsCompleted))
            {
                _tourBanner?.RemoveFromClassList("hidden");
                if (td.IsCompleted)
                {
                    _tourBadge.text = "Recorrido finalizado · Proyección 3D";
                    _tourStateLabel.text = "Preventa";
                    _tourTitle.text = Casa1Config.CtaLabel;
                    _tourSubtitle.text = "Casa 1 en El Tejar, Ibarra · 171,69 m² construidos en terreno de 288,55 m².";
                    _btnTourPause?.AddToClassList("hidden");
                    _btnTourRepeat?.RemoveFromClassList("hidden");
                }
                else
                {
                    var stop = Casa1Config.TourStops[td.CurrentStepIndex];
                    _tourBadge.text = $"Tour guiado · Paso {td.CurrentStepIndex + 1} de {Casa1Config.TourStops.Length}";
                    _tourStateLabel.text = td.IsPaused ? "En pausa" : "En curso";
                    _tourTitle.text = stop.title;
                    _tourSubtitle.text = stop.subtitle;
                    _btnTourPause?.RemoveFromClassList("hidden");
                    _btnTourPause.text = td.IsPaused ? "Reanudar" : "Pausar";
                    _btnTourRepeat?.AddToClassList("hidden");
                }
            }
            else
            {
                _tourBanner?.AddToClassList("hidden");
            }

            // Tab 1: Construcción
            _sliderBuild.SetValueWithoutNotify(app.ConstructionPct);
            _labelBuildPct.text = $"{Mathf.RoundToInt(app.ConstructionPct)} %";
            _btnPlayBuild.text = app.IsPlayingBuild ? "Pausar obra" : "Reproducir obra";
            var st = Casa1Config.Stages[0];
            for (int i = Casa1Config.Stages.Length - 1; i >= 0; i--)
            {
                if (app.ConstructionPct >= Casa1Config.Stages[i].startPct)
                {
                    st = Casa1Config.Stages[i];
                    break;
                }
            }
            _labelBuildStage.text = $"Simulación · {st.label}: {st.description}";

            // Tab 2: Capas
            if (app.modelController != null)
            {
                foreach (var kv in _layerButtons)
                {
                    kv.Value.EnableInClassList("btn-active", app.modelController.GetLayerVisible(kv.Key));
                }
            }

            // Tab 3: Plantas
            foreach (var kv in _floorButtons)
            {
                kv.Value.EnableInClassList("btn-primary", app.CurrentFloor == kv.Key);
            }

            // Tab 4: Instalaciones
            foreach (var kv in _mepButtons)
            {
                kv.Value.EnableInClassList("btn-active", app.CurrentMepFilter == kv.Key);
            }
            _btnToggleXray.text = app.XrayMode ? "Salir de rayos X" : "Activar rayos X";
            _labelMepInfo.text = app.CurrentMepFilter switch
            {
                MepFilter.AguaCaliente => "Agua caliente [Esquemático]: recorrido inferido desde calefón en área de lavado hacia cocina y baños.",
                MepFilter.Datos => "Datos / Internet [Esquemático]: acometida a router en sala y puntos de red en PA.",
                MepFilter.AguaFria => "Agua fría: acometida desde medidor frontal y columna CAP según lámina hidráulica.",
                MepFilter.Desague => "Desagüe: ramales PVC hacia cajas de revisión (CR) y bajantes BALL según lámina hidráulica.",
                MepFilter.Electricidad => "Electricidad: medidor frontal, tablero de control y circuitos PB/PA según lámina eléctrica.",
                _ => "Modo rayos X: muros y estructura semitransparentes en azul. Agua caliente y datos marcados como Esquemático.",
            };

            // Tab 5: Asoleamiento
            _sliderSolarHour.SetValueWithoutNotify(app.SolarHour);
            int h = Mathf.FloorToInt(app.SolarHour);
            int m = Mathf.RoundToInt((app.SolarHour - h) * 60f);
            if (m >= 60) { h++; m = 0; }
            _labelSolarHour.text = $"{h:00}:{m:00}";
            _sliderNorthAzimuth.SetValueWithoutNotify(app.NorthAzimuthDeg);
            _labelNorthAzimuth.text = $"{Mathf.RoundToInt(app.NorthAzimuthDeg)}°";
            if (app.solarSystem != null)
            {
                _labelSolarAngles.text = $"Elevación: {app.solarSystem.LastElevationDeg:F1}° · Azimut: {app.solarSystem.LastAzimuthDeg:F0}° · America/Guayaquil (Referencial)";
            }
            foreach (var kv in _dateButtons)
            {
                kv.Value.EnableInClassList("btn-primary", app.SolarDate == kv.Key);
            }

            // Tab 6: Cortes
            foreach (var kv in _clipButtons)
            {
                kv.Value.EnableInClassList("btn-primary", app.CurrentClipMode == kv.Key);
            }
            if (app.CurrentClipMode == ClipMode.None || app.modelController == null)
            {
                _clipSliderRow?.AddToClassList("hidden");
            }
            else
            {
                _clipSliderRow?.RemoveFromClassList("hidden");
                Bounds b = app.modelController.HouseBounds;
                float min = app.CurrentClipMode == ClipMode.Longitudinal ? b.min.x - 0.3f : app.CurrentClipMode == ClipMode.Transversal ? b.min.z - 0.3f : 0.2f;
                float max = app.CurrentClipMode == ClipMode.Longitudinal ? b.max.x + 0.3f : app.CurrentClipMode == ClipMode.Transversal ? b.max.z + 0.3f : b.max.y + 0.3f;
                _sliderClipOffset.lowValue = min;
                _sliderClipOffset.highValue = max;
                _sliderClipOffset.SetValueWithoutNotify(app.ClipOffset);
                _labelClipOffset.text = $"{app.ClipOffset:F2} m";
            }

            _suppressCallbacks = false;
        }
    }
}
