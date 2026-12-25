using System.Collections.Generic;
using UnityEngine;

namespace Casa1
{
    /// <summary>
    /// Construye las 5 redes de instalaciones técnicas dentro del modelo de Casa 1:
    /// Agua fría, Agua caliente (Esquemático), Desagüe, Electricidad y Datos (Esquemático).
    /// </summary>
    public class Casa1MepBuilder : MonoBehaviour
    {
        public struct MepNode
        {
            public Renderer renderer;
            public MepFilter network;
            public int levelOrder; // 0=terreno, 1=pb, 2=pa, 3=cubierta
        }

        [Header("Materiales MEP (asignados en escena o Resources)")]
        public Material matAguaFria;
        public Material matAguaCaliente;
        public Material matDesague;
        public Material matElectricidad;
        public Material matDatos;

        readonly List<MepNode> _nodes = new List<MepNode>();
        Transform _root;

        public IReadOnlyList<MepNode> Nodes => _nodes;

        public void EnsureBuilt(System.Func<Vector3, Vector3> blenderToWorld)
        {
            if (_root != null) return;
            var existing = transform.Find("MEP_Instalaciones");
            if (existing != null)
            {
                _root = existing;
                CollectExisting();
                return;
            }

            var go = new GameObject("MEP_Instalaciones");
            go.transform.SetParent(transform, false);
            _root = go.transform;

            // 1. Agua fría (azul)
            AddRun(MepFilter.AguaFria, 1, 0.04f, blenderToWorld,
                new Vector3(0.5f, -4.1f, 0.35f), new Vector3(0.5f, -4.1f, 0.12f), new Vector3(0.5f, 0.3f, 0.12f),
                new Vector3(0.35f, 1.3f, 0.12f), new Vector3(0.35f, 6.95f, 0.12f), new Vector3(0.35f, 13.6f, 0.12f), new Vector3(1.7f, 14.3f, 0.12f));
            AddRun(MepFilter.AguaFria, 2, 0.035f, blenderToWorld,
                new Vector3(0.35f, 1.85f, 0.12f), new Vector3(0.35f, 1.85f, 3.05f), new Vector3(2.4f, 1.85f, 3.05f), new Vector3(2.4f, 1.0f, 3.05f));
            AddRun(MepFilter.AguaFria, 2, 0.032f, blenderToWorld,
                new Vector3(2.4f, 1.85f, 3.05f), new Vector3(2.4f, 3.9f, 3.05f), new Vector3(4.55f, 3.9f, 3.05f), new Vector3(4.55f, 3.5f, 3.85f));
            AddFixture(MepFilter.AguaFria, 0, "Medidor_Agua", new Vector3(0.5f, -4.1f, 0.55f), 0.16f, blenderToWorld);
            AddFixture(MepFilter.AguaFria, 1, "Fregadero", new Vector3(0.35f, 6.95f, 1.05f), 0.14f, blenderToWorld);
            AddFixture(MepFilter.AguaFria, 2, "Bano_Master", new Vector3(2.4f, 1.0f, 3.65f), 0.14f, blenderToWorld);
            AddFixture(MepFilter.AguaFria, 2, "Bano_Compartido", new Vector3(4.55f, 3.5f, 3.88f), 0.14f, blenderToWorld);

            // 2. Agua caliente (rojo - Esquemático)
            AddRun(MepFilter.AguaCaliente, 1, 0.03f, blenderToWorld,
                new Vector3(2.4f, 14.35f, 1.45f), new Vector3(2.4f, 14.35f, 0.25f), new Vector3(0.52f, 13.7f, 0.25f),
                new Vector3(0.52f, 7.1f, 0.25f), new Vector3(0.52f, 7.1f, 0.98f));
            AddRun(MepFilter.AguaCaliente, 2, 0.03f, blenderToWorld,
                new Vector3(0.52f, 7.1f, 0.25f), new Vector3(0.52f, 2.0f, 0.25f), new Vector3(0.52f, 2.0f, 3.22f),
                new Vector3(2.55f, 2.0f, 3.22f), new Vector3(2.55f, 1.15f, 3.85f));
            AddFixture(MepFilter.AguaCaliente, 1, "Calefon_Esq", new Vector3(2.4f, 14.35f, 1.55f), 0.18f, blenderToWorld);
            AddFixture(MepFilter.AguaCaliente, 2, "Ducha_Master_Esq", new Vector3(2.55f, 1.15f, 3.9f), 0.14f, blenderToWorld);

            // 3. Desagüe (verde)
            AddRun(MepFilter.Desague, 0, 0.06f, blenderToWorld,
                new Vector3(1.8f, 14.2f, 0.02f), new Vector3(4.3f, 14.2f, 0.02f), new Vector3(7.85f, 8.2f, 0.02f),
                new Vector3(7.85f, 0.4f, 0.02f), new Vector3(7.85f, -4.4f, 0.02f));
            AddRun(MepFilter.Desague, 2, 0.05f, blenderToWorld,
                new Vector3(2.2f, 1.2f, 2.85f), new Vector3(0.25f, 1.2f, 2.85f), new Vector3(0.25f, 1.2f, 0.08f));
            AddRun(MepFilter.Desague, 3, 0.05f, blenderToWorld,
                new Vector3(6.9f, 8.2f, 5.65f), new Vector3(7.4f, 8.2f, 5.65f), new Vector3(7.4f, 8.2f, 0.05f));
            AddFixture(MepFilter.Desague, 0, "CR_Patio", new Vector3(7.85f, 8.2f, 0.08f), 0.22f, blenderToWorld);
            AddFixture(MepFilter.Desague, 0, "CR_Frente", new Vector3(7.85f, -3.5f, 0.08f), 0.22f, blenderToWorld);

            // 4. Electricidad (amarillo)
            AddRun(MepFilter.Electricidad, 1, 0.034f, blenderToWorld,
                new Vector3(0.46f, -4.14f, 1.45f), new Vector3(0.46f, -4.14f, 0.15f), new Vector3(1.8f, -0.2f, 0.15f),
                new Vector3(1.8f, 4.35f, 0.15f), new Vector3(1.8f, 4.35f, 1.55f), new Vector3(1.8f, 4.35f, 2.55f),
                new Vector3(5.4f, 4.35f, 2.55f), new Vector3(5.4f, 1.8f, 2.55f));
            AddRun(MepFilter.Electricidad, 2, 0.028f, blenderToWorld,
                new Vector3(1.8f, 4.35f, 2.55f), new Vector3(1.8f, 4.35f, 5.25f), new Vector3(5.4f, 0.8f, 5.25f));
            AddRun(MepFilter.Electricidad, 3, 0.024f, blenderToWorld,
                new Vector3(1.8f, 4.35f, 5.25f), new Vector3(2.6f, 3.8f, 7.4f), new Vector3(4.9f, 1.8f, 5.85f));
            AddFixture(MepFilter.Electricidad, 0, "Medidor_Luz", new Vector3(0.46f, -4.14f, 1.48f), 0.18f, blenderToWorld);
            AddFixture(MepFilter.Electricidad, 1, "Tablero_Control", new Vector3(1.8f, 4.35f, 1.58f), 0.2f, blenderToWorld);

            // 5. Datos / Internet (cian - Esquemático)
            AddRun(MepFilter.Datos, 1, 0.024f, blenderToWorld,
                new Vector3(0.75f, -4.14f, 0.25f), new Vector3(6.85f, -0.3f, 0.25f), new Vector3(6.85f, 1.7f, 0.25f), new Vector3(6.85f, 1.7f, 0.82f));
            AddRun(MepFilter.Datos, 2, 0.022f, blenderToWorld,
                new Vector3(6.85f, 1.7f, 0.82f), new Vector3(6.85f, 3.6f, 2.6f), new Vector3(3.9f, 3.6f, 3.3f), new Vector3(5.6f, 0.9f, 3.3f));
            AddFixture(MepFilter.Datos, 1, "Router_TV_Esq", new Vector3(6.85f, 1.7f, 0.82f), 0.16f, blenderToWorld);
            AddFixture(MepFilter.Datos, 2, "AP_Hall_Esq", new Vector3(3.9f, 3.6f, 3.35f), 0.15f, blenderToWorld);
        }

        void CollectExisting()
        {
            _nodes.Clear();
            foreach (var r in _root.GetComponentsInChildren<Renderer>(true))
            {
                string n = r.name;
                MepFilter net = n.Contains("AguaCaliente") ? MepFilter.AguaCaliente
                    : n.Contains("AguaFria") ? MepFilter.AguaFria
                    : n.Contains("Desague") ? MepFilter.Desague
                    : n.Contains("Electricidad") ? MepFilter.Electricidad
                    : MepFilter.Datos;
                int lvl = n.Contains("_L3_") ? 3 : n.Contains("_L2_") ? 2 : n.Contains("_L1_") ? 1 : 0;
                _nodes.Add(new MepNode { renderer = r, network = net, levelOrder = lvl });
            }
        }

        Material GetMat(MepFilter net)
        {
            return net switch
            {
                MepFilter.AguaFria => matAguaFria,
                MepFilter.AguaCaliente => matAguaCaliente,
                MepFilter.Desague => matDesague,
                MepFilter.Electricidad => matElectricidad,
                MepFilter.Datos => matDatos,
                _ => matAguaFria,
            };
        }

        void AddRun(MepFilter net, int level, float radius, System.Func<Vector3, Vector3> b2w, params Vector3[] pts)
        {
            var mat = GetMat(net);
            for (int i = 0; i < pts.Length - 1; i++)
            {
                var a = b2w(pts[i]);
                var b = b2w(pts[i + 1]);
                var dir = b - a;
                float len = dir.magnitude;
                if (len < 0.01f) continue;

                var seg = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                seg.name = $"MEP_{net}_L{level}_Seg{i}";
                seg.transform.SetParent(_root, false);
                seg.transform.position = (a + b) * 0.5f;
                seg.transform.up = dir.normalized;
                seg.transform.localScale = new Vector3(radius * 2f, len * 0.5f, radius * 2f);

                var col = seg.GetComponent<Collider>();
                if (col != null) Destroy(col);
                var r = seg.GetComponent<Renderer>();
                r.sharedMaterial = mat;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                _nodes.Add(new MepNode { renderer = r, network = net, levelOrder = level });
            }
        }

        void AddFixture(MepFilter net, int level, string label, Vector3 blenderPos, float size, System.Func<Vector3, Vector3> b2w)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = $"MEP_{net}_L{level}_{label}";
            go.transform.SetParent(_root, false);
            go.transform.position = b2w(blenderPos);
            go.transform.localScale = Vector3.one * size;
            var col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = GetMat(net);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _nodes.Add(new MepNode { renderer = r, network = net, levelOrder = level });
        }

        public void ApplyVisibility(bool xrayActive, bool layerOn, MepFilter filter, FloorFilter floor)
        {
            bool showAny = xrayActive || layerOn;
            for (int i = 0; i < _nodes.Count; i++)
            {
                var node = _nodes[i];
                if (node.renderer == null) continue;
                bool filterOk = filter == MepFilter.Todas || node.network == filter;
                bool floorOk = floor switch
                {
                    FloorFilter.PlantaBaja => node.levelOrder <= 1,
                    FloorFilter.PlantaAlta => node.levelOrder <= 2,
                    _ => true,
                };
                node.renderer.enabled = showAny && filterOk && floorOk;
            }
        }
    }
}
