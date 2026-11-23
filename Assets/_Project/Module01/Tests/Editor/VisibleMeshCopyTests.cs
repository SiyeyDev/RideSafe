using NUnit.Framework;
using UnityEngine;

namespace RideSafe.Module01.Tests
{
    /// <summary>
    /// «Calzado cerrado» tiene dos pares y uno está apagado en la escena; el pedestal y el verde de
    /// elegido enseñaban los dos (cliente, 2026-11-19, 24:10).
    /// </summary>
    public class VisibleMeshCopyTests
    {
        private GameObject _shoes, _copy;
        private Mesh _mesh;

        [SetUp]
        public void SetUp()
        {
            _mesh = TestMeshes.Tetrahedron();
            _shoes = Shoe("E04_shoes_ok", null);
            Shoe("zapatos de seguridad (1)", _shoes.transform);
            Shoe("zapatos de seguridad (2)", _shoes.transform).SetActive(false);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_copy);
            Object.DestroyImmediate(_shoes);
            Object.DestroyImmediate(_mesh);
        }

        private GameObject Shoe(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = _mesh;
            return go;
        }

        [Test]
        public void Lo_apagado_no_se_copia_aunque_su_renderer_este_encendido()
        {
            _copy = VisibleMeshCopy.Of(_shoes.GetComponentsInChildren<MeshRenderer>(true), "copia", null, _shoes.transform);

            Assert.AreEqual(2, _copy.transform.childCount, "Un par: el objeto y «(1)», sin «(2)».");
        }

        [Test]
        public void El_objeto_escondido_de_la_mesa_se_sigue_copiando()
        {
            // WornItemVisibility lo esconde justo antes de copiarlo al pedestal.
            _shoes.SetActive(false);

            _copy = VisibleMeshCopy.Of(_shoes.GetComponentsInChildren<MeshRenderer>(true), "copia", null, _shoes.transform);

            Assert.IsNotNull(_copy, "El pedestal se queda vacío.");
            Assert.AreEqual(2, _copy.transform.childCount);
        }
    }
}
