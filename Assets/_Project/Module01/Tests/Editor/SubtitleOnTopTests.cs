using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace RideSafe.Module01.Tests
{
    /// <summary>
    /// La barra de subtítulos flota a 2 m y una mesa más cerca la tapaba (cliente, 2026-11-19): se
    /// dibuja sin prueba de profundidad.
    /// </summary>
    public class SubtitleOnTopTests
    {
        [Test]
        public void La_barra_de_subtitulos_no_la_tapa_la_escena()
        {
            GameObject root = new GameObject("PF_Subtitles", typeof(RectTransform));
            GameObject panel = new GameObject("Panel", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            panel.transform.SetParent(root.transform, false);
            try
            {
                RideSafe.UI.SubtitleView.DrawOnTop(root.transform);

                Material material = panel.GetComponent<UnityEngine.UI.Image>().material;
                Assert.AreEqual((int)CompareFunction.Always, material.GetInt("unity_GUIZTestMode"));
                Assert.AreNotSame(UnityEngine.UI.Graphic.defaultGraphicMaterial, material,
                    "Se tocó el material compartido de toda la UI.");
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}
