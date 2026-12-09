using System.Collections.Generic;
using UnityEngine;

namespace CachacosInteractive.Traffic
{
    /// <summary>Anything that drives along a lane and must be seen by followers (implemented by TrafficVehicle).</summary>
    public interface ILaneOccupant
    {
        /// <summary>Distance of the occupant's center along the lane it is registered on.</summary>
        float DistanceOnLane { get; }
        /// <summary>Length in meters (bumper to bumper).</summary>
        float Length { get; }
        /// <summary>Current speed in m/s.</summary>
        float Speed { get; }
        Transform Transform { get; }
    }

    /// <summary>
    /// Something that can force vehicles on a lane to stop at a distance (implemented by Crosswalk).
    /// </summary>
    public interface ILaneBlocker
    {
        /// <summary>True (with the stop distance along <paramref name="lane"/>) when vehicles must stop.</summary>
        bool TryGetStopDistance(TrafficLane lane, out float stopDistance);
    }

    /// <summary>Authoring contract used by the editor tools to edit point lists in the Scene view.</summary>
    public interface IEditablePolyline
    {
        /// <summary>Points in local space of <see cref="Transform"/>.</summary>
        List<Vector3> EditablePoints { get; }
        Transform Transform { get; }
        /// <summary>Must be called after the points change so cached paths are rebuilt.</summary>
        void NotifyPointsChanged();
    }
}
