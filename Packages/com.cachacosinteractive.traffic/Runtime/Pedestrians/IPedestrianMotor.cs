using UnityEngine;

namespace CachacosInteractive.Traffic.Pedestrians
{
    /// <summary>
    /// Moves a pedestrian. The <see cref="Pedestrian"/> decides where to go (route, crossings); the motor only moves.
    /// Built-in: <see cref="PathMotor"/> (default, no setup) and <see cref="NavMeshMotor"/> (needs a baked NavMesh).
    /// Implement this interface on a MonoBehaviour to plug your own locomotion (e.g. root motion).
    /// </summary>
    public interface IPedestrianMotor
    {
        void Initialize(Pedestrian owner);
        /// <summary>Move toward a world target at the given speed (m/s). Called every physics tick while walking.</summary>
        void MoveTowards(Vector3 target, float speed, float deltaTime);
        /// <summary>Stop moving (waiting, idle).</summary>
        void Halt();
        /// <summary>Optionally rotate in place to face a direction while halted.</summary>
        void Face(Vector3 direction, float deltaTime);
        /// <summary>Instantly place the pedestrian.</summary>
        void Warp(Vector3 position, Quaternion rotation);
        /// <summary>Disable movement entirely (fallen).</summary>
        void Disable();
        Vector3 Velocity { get; }
    }
}
