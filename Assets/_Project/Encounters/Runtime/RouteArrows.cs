using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RideSafe.Encounters
{
    /// <summary>
    /// Las flechas guía de Daniel se apagan antes de la primera pista de cada evento y vuelven al despejarlo (GDD v2.5
    /// §7.2 y revisión del 14-12: la guía no puede decir cuándo pasar). Solo las de cerca del evento armado; el resto
    /// de la ruta sigue guiando. Se apagan los renderers, no los objetos, como las marcas.
    /// </summary>
    public class RouteArrows : MonoBehaviour
    {
        private static readonly string[] Roots = { "FLECHAS GUIA", "arrow suelo" };

        [SerializeField] private EncounterDirector[] _events = System.Array.Empty<EncounterDirector>();
        [Tooltip("Metros alrededor de la espera del evento en los que no hay flechas mientras está activo.")]
        [SerializeField] private float _radius = 45f;

        private readonly List<Renderer> _arrows = new List<Renderer>();
        private readonly List<Vector3> _centers = new List<Vector3>(); // son estáticas: se miden una vez
        private bool _found;

        public int Hidden { get; private set; }

        private void Update()
        {
            if (!_found)
                Find();
            if (!_found)
                return;
            Hidden = 0;
            for (int i = 0; i < _arrows.Count; i++)
            {
                Renderer arrow = _arrows[i];
                if (arrow == null)
                    continue;
                bool hide = NearActiveEvent(_centers[i]);
                arrow.enabled = !hide;
                if (hide)
                    Hidden++;
            }
        }

        private bool NearActiveEvent(Vector3 point)
        {
            foreach (EncounterDirector director in _events)
            {
                if (director == null || director.Run == null || director.WaitPosition is not Vector3 wait)
                    continue;
                EncounterPhase phase = director.Run.Phase;
                bool active = phase == EncounterPhase.Approach || phase == EncounterPhase.Cue
                              || phase == EncounterPhase.Conflict || phase == EncounterPhase.Frozen;
                if (active && Vector2.Distance(new Vector2(point.x, point.z), new Vector2(wait.x, wait.z)) <= _radius)
                    return true;
            }
            return false;
        }

        private void Find()
        {
            foreach (EncounterDirector director in _events)
                if (director == null || !director.Ready)
                    return; // la ciudad aún no carga
            for (int s = 0; s < SceneManager.sceneCount; s++)
                foreach (GameObject root in SceneManager.GetSceneAt(s).GetRootGameObjects())
                    foreach (string prefix in Roots)
                        if (root.name.StartsWith(prefix))
                            _arrows.AddRange(root.GetComponentsInChildren<Renderer>(true));
            foreach (Renderer arrow in _arrows)
                _centers.Add(arrow.bounds.center);
            _found = true;
            Debug.Log("[Encounters] Flechas guía: " + _arrows.Count + " renderers.");
        }
    }
}
