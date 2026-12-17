using UnityEngine;

namespace RideSafe.Encounters
{
    /// <summary>Trayectoria de un actor: recto hasta una esquina, la dobla redondeada y sigue recto hasta el final.</summary>
    public static class TurnPath
    {
        private const int Steps = 8;

        public static Vector3[] Build(Vector3 start, Vector3 corner, Vector3 end, float radius)
        {
            Vector3 entry = corner + Vector3.ClampMagnitude(start - corner, radius);
            Vector3 exit = corner + Vector3.ClampMagnitude(end - corner, radius);
            var path = new Vector3[Steps + 3];
            path[0] = start;
            for (int i = 0; i <= Steps; i++)
            {
                float t = (float)i / Steps;
                // Bézier cuadrática con la esquina como control: tangente a los dos tramos rectos.
                path[i + 1] = (1f - t) * (1f - t) * entry + 2f * (1f - t) * t * corner + t * t * exit;
            }
            path[Steps + 2] = end;
            return path;
        }
    }
}
