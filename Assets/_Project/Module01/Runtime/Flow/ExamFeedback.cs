using UnityEngine;

namespace RideSafe.Module01
{
    /// <summary>
    /// Los efectos de Daniel (2026-11-24): el chulito con RightExam_SFX cada vez que se elige un
    /// elemento, bueno o malo, y la X con WrongExam_SFX al reprobar una sección. El sonido va
    /// dentro de cada prefab (AudioSource con PlayOnAwake), así que instanciar es todo.
    /// </summary>
    [AddComponentMenu("RideSafe/Module 01/Exam Feedback")]
    public class ExamFeedback : MonoBehaviour
    {
        [SerializeField] private ZoneRunner _runner;
        [SerializeField] private ItemInspector _inspector;
        [SerializeField] private Module01Experience _experience;
        [SerializeField] private Transform _camera;

        [Tooltip("CompleteFX de Daniel: chulito, destellos y RightExam_SFX.")]
        [SerializeField] private GameObject _check;

        [Tooltip("El mismo efecto con la X y WrongExam_SFX.")]
        [SerializeField] private GameObject _cross;

        [SerializeField] private float _checkScale = .3f;
        [SerializeField] private float _crossScale = .5f;
        [Tooltip("Metros delante de la cámara a los que sale la X.")]
        [SerializeField] private float _crossDistance = 1.2f;
        [SerializeField] private float _lifetime = 5f;

        /// <summary>El último efecto instanciado. Para los tests.</summary>
        public GameObject LastSpawned { get; private set; }

        private void OnEnable()
        {
            if (_runner != null) _runner.Selected += ShowCheck;
            if (_experience == null) return;
            _experience.onEppFailed.AddListener(ShowCross);
            _experience.onVehicleFailed.AddListener(ShowCross);
        }

        private void OnDisable()
        {
            if (_runner != null) _runner.Selected -= ShowCheck;
            if (_experience == null) return;
            _experience.onEppFailed.RemoveListener(ShowCross);
            _experience.onVehicleFailed.RemoveListener(ShowCross);
        }

        // Sobre el pedestal, que es donde se estaba mirando al pulsar «Sí».
        private void ShowCheck(SafetyItemSO _)
        {
            if (_inspector != null && _inspector.Stage != null)
                Spawn(_check, _inspector.Stage.position, _checkScale);
        }

        private void ShowCross()
        {
            if (_camera != null)
                Spawn(_cross, _camera.position + _camera.forward * _crossDistance, _crossScale);
        }

        private void Spawn(GameObject prefab, Vector3 at, float scale)
        {
            if (prefab == null || _camera == null)
                return;
            // Con la rotación de la cámara: el prefab está armado mirando hacia +z.
            GameObject fx = Instantiate(prefab, at, _camera.rotation);
            fx.transform.localScale = Vector3.one * scale;
            Destroy(fx, _lifetime);
            LastSpawned = fx;
        }
    }
}
