using System.Collections.Generic;
using RideSafe.UI;
using UnityEngine;

namespace RideSafe.Module01
{
    /// <summary>
    /// La barra segmentada del encabezado de inspección: un segmento por punto del vehículo,
    /// revisado en cyan y pendiente en azul tenue (gramática G4 y G10 del plan de la revisión del
    /// 24-11). Es la capa técnica de inspección dentro del cartel ya aprobado: no tiene malla ni
    /// sprite propio, son <c>Image</c> planas del ancho que les toque.
    /// <para>
    /// Se actualiza por evento —quien la usa llama a <see cref="Set"/> cuando cambia el progreso—,
    /// nunca consultando en Update (skill unity-ui-patterns). No recibe clics.
    /// </para>
    /// </summary>
    [AddComponentMenu("RideSafe/Module 01/Inspection Progress Bar")]
    [RequireComponent(typeof(RectTransform))]
    public class InspectionProgressBar : MonoBehaviour
    {
        /// <summary>Hueco entre segmentos, en unidades del canvas.</summary>
        public const float Gap = 4f;

        private const string SegmentName = "Segment";

        private readonly List<UnityEngine.UI.Image> _segments = new List<UnityEngine.UI.Image>();
        private int _total;

        public int SegmentCount => _total;
        public int FilledSegments { get; private set; }

        /// <summary>Pinta <paramref name="done"/> de <paramref name="total"/> segmentos como revisados.</summary>
        public void Set(int done, int total)
        {
            _total = Mathf.Max(0, total);
            FilledSegments = Mathf.Clamp(done, 0, _total);
            EnsureSegments(_total);
            Layout();
            for (int i = 0; i < _segments.Count; i++)
            {
                bool used = i < _total;
                _segments[i].gameObject.SetActive(used);
                if (used)
                    _segments[i].color = i < FilledSegments ? UITokens.ResolvedCyan : UITokens.PendingSegment;
            }
        }

        /// <summary>El cartel se ajusta a su texto después de pintar el progreso: se vuelve a repartir.</summary>
        private void OnRectTransformDimensionsChange()
        {
            if (_segments.Count > 0)
                Layout();
        }

        private void EnsureSegments(int count)
        {
            if (_segments.Count == 0)
                foreach (Transform child in transform)
                    if (child.name.StartsWith(SegmentName) && child.TryGetComponent(out UnityEngine.UI.Image saved))
                        _segments.Add(saved);
            while (_segments.Count < count)
            {
                var go = new GameObject(SegmentName + _segments.Count, typeof(RectTransform), typeof(UnityEngine.UI.Image));
                go.layer = gameObject.layer;
                go.transform.SetParent(transform, false);
                UnityEngine.UI.Image image = go.GetComponent<UnityEngine.UI.Image>();
                image.raycastTarget = false;
                _segments.Add(image);
            }
        }

        private void Layout()
        {
            if (_total == 0)
                return;
            Rect area = ((RectTransform)transform).rect;
            float width = (area.width - Gap * (_total - 1)) / _total;
            for (int i = 0; i < _total; i++)
            {
                RectTransform rect = _segments[i].rectTransform;
                rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, .5f);
                rect.sizeDelta = new Vector2(Mathf.Max(0f, width), area.height);
                rect.anchoredPosition = new Vector2(i * (width + Gap), 0f);
            }
        }
    }
}
