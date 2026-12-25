using System;
using System.Collections.Generic;
using UnityEngine;

namespace Casa1
{
    /// <summary>
    /// Controla la visibilidad compuesta del modelo Casa1.fbx y sus grupos:
    /// Progreso constructivo (0..100%) x Capas (8) x Plantas x Rayos X x Cortes.
    /// </summary>
    public class Casa1ModelController : MonoBehaviour
    {
        public class TrackedPart
        {
            public Renderer renderer;
            public Material[] originalMaterials;
            public LayerId layer;
            public int levelOrder; // 0=terreno, 1=pb, 2=pa, 3=cubierta
            public int stage;      // 0..6
            public float stageOrder;
            public bool isGlass;
            public bool isStructureOrFoundation;
            public bool isUpperCeilingForPB;
            public bool isUpperCeilingForPA;
            public Vector3 baseLocalPos;
            public Bounds worldBounds;
        }

        [Header("Referencias del Modelo y Auxiliares")]
        public Transform casaRoot;
        public Material xrayStructureMaterial;
        public Material xrayWallMaterial;
        public Material sectionPlaneMaterial;
        public Casa1MepBuilder mepBuilder;

        readonly List<TrackedPart> _parts = new List<TrackedPart>();
        readonly Dictionary<LayerId, bool> _layers = new Dictionary<LayerId, bool>();
        Transform _sectionPlaneVisual;
        Bounds _houseBounds;
        bool _initialized;

        public Bounds HouseBounds => _houseBounds;

        public void Initialize()
        {
            if (_initialized) return;
            _initialized = true;

            foreach (LayerId lid in Enum.GetValues(typeof(LayerId)))
            {
                _layers[lid] = lid != LayerId.Instalaciones;
            }

            if (casaRoot == null)
            {
                var found = GameObject.Find("Casa1") ?? GameObject.Find("Casa1_Modelo");
                if (found != null) casaRoot = found.transform;
            }

            _houseBounds = new Bounds(Vector3.zero, new Vector3(14f, 8f, 20f));
            bool boundsInit = false;

            if (casaRoot != null)
            {
                var renderers = casaRoot.GetComponentsInChildren<Renderer>(true);
                foreach (var r in renderers)
                {
                    ClassifyAndRegister(r, ref boundsInit);
                }
            }

            if (mepBuilder == null)
            {
                mepBuilder = GetComponent<Casa1MepBuilder>();
            }
            if (mepBuilder != null)
            {
                mepBuilder.EnsureBuilt(BlenderToWorld);
            }

            CreateSectionIndicator();
        }

        public Vector3 BlenderToWorld(Vector3 blenderPos)
        {
            if (casaRoot != null)
            {
                // En Casa1.fbx los vértices locales están en (-bx, by, bz). TransformPoint aplica rotación y posición de escena.
                return casaRoot.TransformPoint(new Vector3(-blenderPos.x, blenderPos.y, blenderPos.z));
            }
            return Casa1Config.BlenderToUnity(blenderPos.x, blenderPos.y, blenderPos.z);
        }

        void ClassifyAndRegister(Renderer r, ref bool boundsInit)
        {
            string path = GetHierarchyPath(r.transform).ToLowerInvariant();
            string objName = r.name.ToLowerInvariant();

            LayerId layer = LayerId.Muros;
            int levelOrder = 1;
            int stage = 3;
            bool isGlass = false;
            bool isStruct = false;

            foreach (var mat in r.sharedMaterials)
            {
                if (mat != null && mat.name.ToLowerInvariant().Contains("vidrio"))
                {
                    isGlass = true;
                    break;
                }
            }

            if (path.Contains("00_entorno"))
            {
                layer = LayerId.Entorno;
                levelOrder = 0;
                stage = 0;
            }
            else if (path.Contains("01_cimentacion"))
            {
                layer = LayerId.Cimentacion;
                levelOrder = 0;
                stage = 1;
                isStruct = true;
            }
            else if (path.Contains("02_estructura_pb"))
            {
                layer = LayerId.Estructura;
                levelOrder = 1;
                stage = 2;
                isStruct = true;
            }
            else if (path.Contains("03_muros_pb"))
            {
                layer = LayerId.Muros;
                levelOrder = 1;
                stage = objName.Contains("piso") || objName.Contains("gypsum") || objName.Contains("led") ? 5 : 3;
            }
            else if (path.Contains("04_estructura_pa"))
            {
                layer = LayerId.Estructura;
                levelOrder = 2;
                stage = 4;
                isStruct = true;
            }
            else if (path.Contains("05_muros_pa"))
            {
                layer = LayerId.Muros;
                levelOrder = 2;
                stage = objName.Contains("piso") ? 5 : 4;
            }
            else if (path.Contains("06_cubierta_terraza"))
            {
                layer = objName.Contains("losa") || objName.Contains("techo") ? LayerId.Estructura : LayerId.Muros;
                levelOrder = 3;
                stage = objName.Contains("losa") ? 4 : objName.Contains("piso") || objName.Contains("tierra") ? 5 : 4;
                isStruct = layer == LayerId.Estructura;
            }
            else if (path.Contains("07_fachada_carpinteria"))
            {
                layer = LayerId.Fachada;
                float yc = r.bounds.center.y;
                if (objName.Contains("picnic"))
                {
                    levelOrder = 1;
                    stage = 5;
                }
                else
                {
                    levelOrder = yc > 5.4f ? 3 : yc > 2.75f ? 2 : objName.Contains("lindero") || objName.Contains("reja") || objName.Contains("pilar") || objName.Contains("murete") ? 0 : 1;
                    stage = objName.Contains("lindero") || objName.Contains("reja") || objName.Contains("pilar") || objName.Contains("murete") || objName.Contains("lama") ? 6 : 5;
                }
            }
            else if (path.Contains("08_mobiliario_pb"))
            {
                layer = LayerId.Mobiliario;
                levelOrder = 1;
                stage = 6;
            }
            else if (path.Contains("09_mobiliario_pa"))
            {
                layer = LayerId.Mobiliario;
                levelOrder = 2;
                stage = 6;
            }
            else if (path.Contains("10_mobiliario_terraza"))
            {
                layer = LayerId.Mobiliario;
                levelOrder = 3;
                stage = 6;
            }
            else if (path.Contains("11_jardineria"))
            {
                bool outsideLot = Mathf.Abs(r.bounds.center.x - 0.5f) > 16f || Mathf.Abs(r.bounds.center.z - 2.0f) > 18f;
                if (outsideLot)
                {
                    layer = LayerId.Entorno;
                    levelOrder = 0;
                    stage = 0;
                }
                else
                {
                    layer = LayerId.Jardineria;
                    levelOrder = r.bounds.center.y > 5.2f ? 3 : 0;
                    stage = 6;
                }
            }

            if (layer != LayerId.Entorno)
            {
                if (!boundsInit)
                {
                    _houseBounds = r.bounds;
                    boundsInit = true;
                }
                else
                {
                    _houseBounds.Encapsulate(r.bounds);
                }
            }

            bool isCeilPB = levelOrder == 2 && (objName.Contains("losa") && !objName.Contains("ala"));
            bool isCeilPA = levelOrder == 3 && objName.Contains("losa");
            float hNorm = Mathf.Clamp01(r.bounds.center.y / 8.0f);

            _parts.Add(new TrackedPart
            {
                renderer = r,
                originalMaterials = r.sharedMaterials,
                layer = layer,
                levelOrder = levelOrder,
                stage = stage,
                stageOrder = hNorm,
                isGlass = isGlass,
                isStructureOrFoundation = isStruct,
                isUpperCeilingForPB = isCeilPB,
                isUpperCeilingForPA = isCeilPA,
                baseLocalPos = r.transform.localPosition,
                worldBounds = r.bounds,
            });
        }

        static string GetHierarchyPath(Transform t)
        {
            var stack = new Stack<string>();
            while (t != null)
            {
                stack.Push(t.name);
                t = t.parent;
            }
            return string.Join("/", stack);
        }

        void CreateSectionIndicator()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = "Casa1_SectionPlaneIndicator";
            go.transform.SetParent(transform, false);
            var col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            var r = go.GetComponent<Renderer>();
            if (sectionPlaneMaterial != null) r.sharedMaterial = sectionPlaneMaterial;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            go.SetActive(false);
            _sectionPlaneVisual = go.transform;
        }

        public bool GetLayerVisible(LayerId id) => _layers.TryGetValue(id, out var v) ? v : true;

        public void SetLayerVisible(LayerId id, bool visible) => _layers[id] = visible;

        public void ResetAllLayers()
        {
            foreach (LayerId lid in Enum.GetValues(typeof(LayerId)))
            {
                _layers[lid] = lid != LayerId.Instalaciones;
            }
        }

        public void ApplyCompositeState(
            float constructionPct,
            FloorFilter floor,
            bool xrayMode,
            MepFilter mepFilter,
            ClipMode clipMode,
            float clipOffset
        )
        {
            Initialize();

            for (int i = 0; i < _parts.Count; i++)
            {
                var p = _parts[i];
                if (p.renderer == null) continue;

                // 1. Capas
                bool layerOk = GetLayerVisible(p.layer);

                // 2. Plantas
                bool floorOk = floor switch
                {
                    FloorFilter.Completa => true,
                    FloorFilter.PlantaBaja => p.levelOrder <= 1 && !p.isUpperCeilingForPB,
                    FloorFilter.PlantaAlta => p.levelOrder <= 2 && !p.isUpperCeilingForPA,
                    FloorFilter.Cubierta => true,
                    _ => true,
                };

                // 3. Construcción (0..100%)
                bool stageOk = true;
                float lift = 0f;
                if (p.stage > 0)
                {
                    var st = Casa1Config.Stages[Mathf.Clamp(p.stage, 0, Casa1Config.Stages.Length - 1)];
                    float thresh = st.startPct + (st.endPct - st.startPct) * (p.stageOrder * 0.65f);
                    stageOk = constructionPct >= thresh;
                    if (stageOk && constructionPct < st.endPct)
                    {
                        float t = Mathf.Clamp01((constructionPct - thresh) / Mathf.Max(2f, (st.endPct - thresh) * 0.45f));
                        lift = (1f - t) * 0.6f;
                    }
                }

                // 4. Corte espacial (Longitudinal / Transversal / Horizontal)
                bool clipOk = true;
                if (clipMode != ClipMode.None && p.layer != LayerId.Entorno)
                {
                    Vector3 min = p.worldBounds.min;
                    Vector3 c = p.worldBounds.center;
                    if (clipMode == ClipMode.Longitudinal) clipOk = c.x <= clipOffset + 0.05f && min.x <= clipOffset;
                    else if (clipMode == ClipMode.Transversal) clipOk = c.z <= clipOffset + 0.05f && min.z <= clipOffset;
                    else if (clipMode == ClipMode.Horizontal) clipOk = min.y <= clipOffset;
                }

                // 5. Rayos X
                bool visible = layerOk && floorOk && stageOk && clipOk;
                if (xrayMode && visible)
                {
                    if (p.layer == LayerId.Mobiliario)
                    {
                        visible = false;
                    }
                    else if (!p.isGlass && p.layer != LayerId.Entorno && p.layer != LayerId.Jardineria)
                    {
                        var targetMat = p.isStructureOrFoundation ? xrayStructureMaterial : xrayWallMaterial;
                        if (targetMat != null)
                        {
                            var arr = new Material[p.originalMaterials.Length];
                            for (int k = 0; k < arr.Length; k++) arr[k] = targetMat;
                            p.renderer.sharedMaterials = arr;
                        }
                    }
                }
                else
                {
                    if (p.renderer.sharedMaterials != p.originalMaterials)
                    {
                        p.renderer.sharedMaterials = p.originalMaterials;
                    }
                }

                p.renderer.enabled = visible;
                if (lift > 0.0001f && p.renderer.transform.parent != null)
                {
                    Vector3 localLift = p.renderer.transform.parent.InverseTransformVector(Vector3.up * lift);
                    p.renderer.transform.localPosition = p.baseLocalPos + localLift;
                }
                else
                {
                    p.renderer.transform.localPosition = p.baseLocalPos + new Vector3(0f, 0f, lift);
                }
            }

            if (mepBuilder != null)
            {
                mepBuilder.ApplyVisibility(xrayMode, GetLayerVisible(LayerId.Instalaciones), mepFilter, floor);
            }

            UpdateSectionPlaneVisual(clipMode, clipOffset);
        }

        void UpdateSectionPlaneVisual(ClipMode mode, float offset)
        {
            if (_sectionPlaneVisual == null) return;
            if (mode == ClipMode.None)
            {
                _sectionPlaneVisual.gameObject.SetActive(false);
                return;
            }
            _sectionPlaneVisual.gameObject.SetActive(true);
            Vector3 c = _houseBounds.center;
            Vector3 s = _houseBounds.size;
            if (mode == ClipMode.Longitudinal)
            {
                _sectionPlaneVisual.position = new Vector3(offset, c.y, c.z);
                _sectionPlaneVisual.rotation = Quaternion.Euler(0f, 90f, 0f);
                _sectionPlaneVisual.localScale = new Vector3(s.z + 4f, s.y + 3f, 1f);
            }
            else if (mode == ClipMode.Transversal)
            {
                _sectionPlaneVisual.position = new Vector3(c.x, c.y, offset);
                _sectionPlaneVisual.rotation = Quaternion.identity;
                _sectionPlaneVisual.localScale = new Vector3(s.x + 4f, s.y + 3f, 1f);
            }
            else
            {
                _sectionPlaneVisual.position = new Vector3(c.x, offset, c.z);
                _sectionPlaneVisual.rotation = Quaternion.Euler(90f, 0f, 0f);
                _sectionPlaneVisual.localScale = new Vector3(s.x + 4f, s.z + 4f, 1f);
            }
        }
    }
}
