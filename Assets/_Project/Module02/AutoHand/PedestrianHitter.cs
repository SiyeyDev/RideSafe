using CachacosInteractive.Traffic.Pedestrians;
using UnityEngine;

namespace RideSafe.Module02.AutoHand
{
    /// <summary>
    /// Tumba a los peatones que la bici en marcha toca. La bici y ellos son cinemáticos, así que la física no avisa
    /// del choque. Es ambiente: no puntúa.
    /// </summary>
    public class PedestrianHitter : MonoBehaviour
    {
        private const float MinSpeed = 0.6f; // m/s: maniobrando casi parado no tumba a nadie.
        private const float BodyRadius = 0.25f;

        [SerializeField] private RideRigSpike _ride;
        [SerializeField] private BoxCollider _body;

        private void Update()
        {
            if (!_ride.IsRiding || _ride.Speed < MinSpeed)
                return;
            foreach (Pedestrian person in Pedestrian.All)
                if (person.State != PedestrianState.Fallen && Touches(person.transform.position))
                    KnockDown(person);
        }

        private bool Touches(Vector3 feet)
        {
            Vector3 local = transform.InverseTransformPoint(feet) - _body.center;
            Vector3 reach = _body.size * 0.5f;
            return Mathf.Abs(local.x) < reach.x + BodyRadius && Mathf.Abs(local.z) < reach.z + BodyRadius
                && Mathf.Abs(local.y) < _body.size.y;
        }

        /// <summary>La animación cae de espaldas: mirando hacia la bici, el cuerpo sale en el sentido del golpe.</summary>
        private void KnockDown(Pedestrian person)
        {
            Quaternion facing = Quaternion.LookRotation(-transform.forward);
            person.Fall(_ride.gameObject, _ride.Speed * 3.6f, transform.forward * _ride.Speed);
            person.transform.rotation = facing;
        }
    }
}
