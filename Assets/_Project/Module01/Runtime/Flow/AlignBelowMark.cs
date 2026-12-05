using UnityEngine;

namespace RideSafe.Module01
{
    /// <summary>
    /// Revisión 24-11, T10: la tarjeta de «¡Felicitaciones!» de los EPP, centrada bajo el logo de la
    /// pared y con aire entre los dos. La tarjeta vive en un canvas que va con la cabeza: el logo se
    /// proyecta sobre el plano de ese canvas por el rayo cámara→logo, y se coloca una vez al abrirla.
    /// </summary>
    public static class AlignBelowMark
    {
        /// <summary>Aire entre el borde inferior del logo y el superior de la tarjeta, en unidades del canvas.</summary>
        public const float Gap = 20f;

        /// <summary>Lo más que se desplaza la tarjeta desde donde estaba, en unidades del canvas.</summary>
        public static readonly Vector2 Limits = new Vector2(400f, 400f);

        /// <summary>
        /// Centro de la tarjeta: en x, el del logo; en y, su mitad por debajo del borde inferior del logo
        /// más el aire. Todo en el espacio local del padre de la tarjeta.
        /// </summary>
        public static Vector2 OffsetFor(Vector3 markLocal, float markBottomLocal, float panelHalfHeight, float gap) =>
            new Vector2(markLocal.x, markBottomLocal - gap - panelHalfHeight);

        /// <summary>
        /// Cuánto se mueve el centro de la tarjeta de <paramref name="now"/> a <paramref name="target"/>, sin
        /// pasar de <paramref name="limits"/>. Se limita el desplazamiento, no la posición: el origen del
        /// padre no tiene por qué ser el centro de la vista (la caja del logro cuelga de su esquina).
        /// </summary>
        public static Vector2 StepFor(Vector2 now, Vector2 target, Vector2 limits)
        {
            Vector2 step = target - now;
            return new Vector2(Mathf.Clamp(step.x, -limits.x, limits.x), Mathf.Clamp(step.y, -limits.y, limits.y));
        }

        /// <summary>
        /// Mueve <paramref name="panel"/> bajo <paramref name="mark"/> visto desde <paramref name="camera"/>.
        /// Devuelve false, sin mover nada, si el logo no está delante de la cámara.
        /// </summary>
        public static bool Apply(RectTransform panel, Renderer mark, Camera camera)
        {
            RectTransform space = panel == null ? null : panel.parent as RectTransform;
            if (space == null || mark == null || camera == null)
                return false;
            Bounds b = mark.bounds;
            Vector3 viewport = camera.WorldToViewportPoint(b.center);
            if (viewport.z <= 0f || viewport.x < 0f || viewport.x > 1f || viewport.y < 0f || viewport.y > 1f)
                return false;

            var plane = new Plane(space.forward, panel.position);
            if (!Project(camera.transform.position, b.center, plane, space, out Vector3 center)
                || !Project(camera.transform.position, new Vector3(b.center.x, VisibleBottom(mark), b.center.z), plane, space, out Vector3 bottom))
                return false;

            Vector2 target = OffsetFor(center, bottom.y, panel.rect.height * .5f, Gap);
            Vector2 now = (Vector2)panel.localPosition + Vector2.Scale(new Vector2(.5f, .5f) - panel.pivot, panel.rect.size);
            panel.anchoredPosition += StepFor(now, target, Limits);
            return true;
        }

        /// <summary>
        /// Altura del borde inferior de lo que se ve del logo. La caja del renderer incluye el margen
        /// transparente del PNG (en el taller, medio logo por debajo) y dejaba la tarjeta detrás de la
        /// mesa; la malla «Tight» del sprite sigue los píxeles opacos.
        /// </summary>
        public static float VisibleBottom(Renderer mark)
        {
            var sprite = mark as SpriteRenderer;
            if (sprite == null || sprite.sprite == null)
                return mark.bounds.min.y;
            float lowest = float.MaxValue;
            foreach (Vector2 vertex in sprite.sprite.vertices)
                lowest = Mathf.Min(lowest, sprite.transform.TransformPoint(vertex).y);
            return lowest < float.MaxValue ? lowest : mark.bounds.min.y;
        }

        private static bool Project(Vector3 eye, Vector3 world, Plane plane, Transform space, out Vector3 local)
        {
            var ray = new Ray(eye, world - eye);
            local = default;
            if (!plane.Raycast(ray, out float enter))
                return false;
            local = space.InverseTransformPoint(ray.GetPoint(enter));
            return true;
        }
    }
}
