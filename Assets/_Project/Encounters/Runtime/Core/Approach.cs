using UnityEngine;

namespace RideSafe.Encounters
{
    /// <summary>Geometría del acercamiento del alumno a un cruce, en planta.</summary>
    public static class Approach
    {
        /// <summary>
        /// ¿Sigue el alumno antes del cruce, viniendo en <paramref name="direction"/>? Si el actor despeja el cruce
        /// con el alumno ya pasado, el alumno no cedió: no se le felicita.
        /// </summary>
        public static bool IsBefore(Vector3 rider, Vector3 crossing, Vector3 direction) =>
            Vector2.Dot(new Vector2(crossing.x - rider.x, crossing.z - rider.z), new Vector2(direction.x, direction.z)) > 0f;
    }
}
