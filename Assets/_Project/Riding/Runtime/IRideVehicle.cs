using UnityEngine;

namespace RideSafe.Riding
{
    /// <summary>
    /// Lo único que los eventos saben del vehículo que conduce el alumno, sea e-bike, patineta o moto.
    /// Cada vehículo concreto lo implementa con un adaptador.
    /// </summary>
    public interface IRideVehicle
    {
        /// <summary>Metros por segundo, hacia delante.</summary>
        float Speed { get; }
        Pose Pose { get; }
        /// <summary>De 0 a 1.</summary>
        float FrontBrake { get; }
        /// <summary>De 0 a 1.</summary>
        float RearBrake { get; }
        bool IsRiding { get; }
        /// <summary>Lo deja quieto en esa pose, listo para seguir conduciendo.</summary>
        void PlaceAt(Pose pose);
    }
}
