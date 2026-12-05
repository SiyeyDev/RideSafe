using System;
using UnityEngine;

namespace RideSafe.Module01
{
    /// <summary>
    /// Cómo se enseña un elemento en el pedestal cuando el tamaño común no le sirve (revisión 24-11,
    /// T11). Una chaqueta normalizada a los 32 cm de siempre parece de niño; con su tamaño adulto,
    /// girada a tres cuartos y algo más lejos, se lee como prenda. Todo a cero = lo de siempre.
    /// </summary>
    [Serializable]
    public struct ItemPresentation
    {
        [Tooltip("Tamaño del lado mayor en el pedestal, en metros. 0 = el de siempre (ItemInspector.DisplaySize).")]
        public float DisplaySize;

        [Tooltip("Giro inicial en el pedestal, en grados: 0 = de frente al aprendiz.")]
        public float InitialYaw;

        [Tooltip("Cuánto se aleja del aprendiz para caber entero, en metros.")]
        public float ExtraDistance;

        public ItemPresentation(float displaySize, float initialYaw, float extraDistance)
        {
            DisplaySize = displaySize;
            InitialYaw = initialYaw;
            ExtraDistance = extraDistance;
        }
    }
}
