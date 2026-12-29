using UnityEngine;
using UnityEngine.UI;

namespace RideSafe.Encounters
{
    /// <summary>
    /// Pinta una insignia llena hasta <c>fill</c> (0, ½ o 1, Esteban 15-12): la imagen de abajo en gris y, encima, la
    /// misma en color recortada de abajo arriba. Así Cindy solo cambia la imagen y el llenado sale igual.
    /// </summary>
    public static class BadgeFill
    {
        public static readonly Color Missing = new Color(0.55f, 0.55f, 0.55f, 0.55f);
        private const string FillName = "BadgeFill";

        /// <param name="gray">La versión en gris que dibujó Cindy (16-12); sin ella, la misma imagen teñida de gris.</param>
        public static void Apply(Image picture, float fill, Sprite gray = null)
        {
            if (picture == null || picture.sprite == null)
                return;
            Transform old = picture.transform.Find(FillName);
            Image top = old != null ? old.GetComponent<Image>() : CreateTop(picture);
            top.sprite = picture.sprite;
            picture.sprite = gray != null ? gray : picture.sprite;
            picture.color = gray != null ? Color.white : Missing;
            top.preserveAspect = picture.preserveAspect;
            top.type = Image.Type.Filled;
            top.fillMethod = Image.FillMethod.Vertical;
            top.fillOrigin = (int)Image.OriginVertical.Bottom;
            top.fillAmount = Mathf.Clamp01(fill);
            top.color = Color.white;
        }

        private static Image CreateTop(Image picture)
        {
            var rect = new GameObject(FillName, typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
            rect.SetParent(picture.transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var image = rect.GetComponent<Image>();
            image.raycastTarget = false;
            return image;
        }
    }
}
