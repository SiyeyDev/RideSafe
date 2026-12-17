using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RideSafe.Module01
{
    /// <summary>
    /// Un aro más en otra pieza del mismo punto: las dos llantas y las dos luces llevan cada una el
    /// suyo, y los dos se ponen en ✓ a la vez (reunión 09-12: 8 aros en la e-bike para los mismos 6
    /// puntos). El eco copia lo que enseña el aro principal; su zona de clic sube hasta la misma
    /// entidad, así que apuntar a cualquiera de los dos es apuntar al punto.
    /// </summary>
    public partial class InspectionMarker
    {
        public const string EchoName = "Echo";

        private readonly List<Transform> _echoes = new List<Transform>();

        /// <summary>Los aros de las otras piezas. Para tests.</summary>
        public IReadOnlyList<Transform> Echoes => _echoes;

        /// <summary>Pone un eco del aro en cada posición de mundo, y quita los de antes.</summary>
        public void SetEchoes(IEnumerable<Vector3> positions)
        {
            foreach (Transform echo in _echoes)
                if (echo != null)
                {
                    if (Application.isPlaying) Destroy(echo.gameObject);
                    else DestroyImmediate(echo.gameObject);
                }
            _echoes.Clear();
            EnsureDot();
            if (_billboard == null || _dot == null)
                return;
            foreach (Vector3 position in positions)
            {
                Transform echo = Instantiate(_billboard, _billboard.parent);
                echo.name = EchoName;
                // Solo el aro, su relleno y su clic: la etiqueta con el nombre la lleva el principal.
                var extra = new List<GameObject>();
                foreach (Transform child in echo)
                    if (child.name != DotName && child.name != ClickAreaName)
                        extra.Add(child.gameObject);
                foreach (GameObject go in extra)
                {
                    if (Application.isPlaying) Destroy(go);
                    else DestroyImmediate(go);
                }
                echo.position = position + _billboard.position - transform.position;
                _echoes.Add(echo);
            }
            SyncEchoes();
        }

        private void SyncEchoes()
        {
            if (_echoes.Count == 0 || _billboard == null)
                return;
            bool visible = _billboard.gameObject.activeSelf;
            Image fill = _fill;
            foreach (Transform echo in _echoes)
            {
                if (echo == null)
                    continue;
                echo.gameObject.SetActive(visible);
                if (!visible)
                    continue;
                echo.localScale = _billboard.localScale;
                if (_head != null)
                {
                    Vector3 away = echo.position - _head.position;
                    if (away.sqrMagnitude > .0001f)
                        echo.rotation = Quaternion.LookRotation(away, Vector3.up);
                }
                Transform dot = echo.Find(DotName);
                if (dot == null)
                    continue;
                RawImage ring = dot.GetComponent<RawImage>();
                ring.texture = _dot.texture;
                ring.color = _dot.color;
                dot.localScale = _dot.rectTransform.localScale;
                Transform echoFill = dot.Find(FillName);
                if (echoFill != null && fill != null)
                {
                    echoFill.gameObject.SetActive(fill.gameObject.activeSelf);
                    echoFill.GetComponent<Image>().fillAmount = fill.fillAmount;
                }
            }
        }
    }
}
