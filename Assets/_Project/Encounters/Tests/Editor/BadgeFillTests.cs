using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace RideSafe.Encounters.Tests
{
    public class BadgeFillTests
    {
        private GameObject _root;

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_root);

        private Image Picture()
        {
            _root = new GameObject("Picture", typeof(RectTransform), typeof(Image));
            var image = _root.GetComponent<Image>();
            image.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), Vector2.one * 0.5f);
            return image;
        }

        [TestCase(0f), TestCase(0.5f), TestCase(1f)]
        public void Colored_copy_fills_from_the_bottom_over_a_gray_base(float fill)
        {
            Image picture = Picture();

            BadgeFill.Apply(picture, fill);

            var top = picture.transform.Find("BadgeFill").GetComponent<Image>();
            Assert.That(picture.color, Is.EqualTo(BadgeFill.Missing), "lo que falta, en gris");
            Assert.That(top.sprite, Is.SameAs(picture.sprite), "la misma imagen: Cindy solo cambia el sprite");
            Assert.That(top.type, Is.EqualTo(Image.Type.Filled));
            Assert.That(top.fillMethod, Is.EqualTo(Image.FillMethod.Vertical));
            Assert.That(top.fillAmount, Is.EqualTo(fill));
        }

        [Test]
        public void With_Cindys_gray_version_the_base_uses_it_untinted()
        {
            Image picture = Picture();
            Sprite color = picture.sprite;
            Sprite gray = Sprite.Create(Texture2D.blackTexture, new Rect(0, 0, 4, 4), Vector2.one * 0.5f);

            BadgeFill.Apply(picture, 0.5f, gray);

            var top = picture.transform.Find("BadgeFill").GetComponent<Image>();
            Assert.That(picture.sprite, Is.SameAs(gray));
            Assert.That(picture.color, Is.EqualTo(Color.white), "ya viene en gris: sin teñir");
            Assert.That(top.sprite, Is.SameAs(color), "encima, la de color");
            Assert.That(top.fillAmount, Is.EqualTo(0.5f));
        }

        [Test]
        public void Applying_again_reuses_the_fill()
        {
            Image picture = Picture();

            BadgeFill.Apply(picture, 0.5f);
            BadgeFill.Apply(picture, 1f);

            Assert.That(picture.transform.childCount, Is.EqualTo(1));
            Assert.That(picture.transform.GetChild(0).GetComponent<Image>().fillAmount, Is.EqualTo(1f));
        }
    }
}
