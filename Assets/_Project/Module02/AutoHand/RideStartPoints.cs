using UnityEngine;

namespace RideSafe.Module02.AutoHand
{
    /// <summary>Prototipo: antes de empezar, X cambia el modo; conduciendo y parado, salta entre puntos del recorrido.</summary>
    public class RideStartPoints : MonoBehaviour
    {
        [SerializeField] private RideRigSpike _spike;
        [SerializeField] private Transform[] _points;

        private bool _wasPressed;
        private int _index;

        private void Update()
        {
            bool pressed = _spike.Mounted.IsPressed(RideButton.LeftPrimary);
            if (pressed && !_wasPressed)
            {
                if (_spike.IsRiding)
                    Next();
                else
                    _spike.NextMode();
            }
            _wasPressed = pressed;
        }

        public void Next()
        {
            if (!_spike.IsRiding || _spike.Speed > 0f)
                return;
            _index = (_index + 1) % _points.Length;
            _spike.MoveTo(_points[_index].position, _points[_index].eulerAngles.y);
        }
    }
}
