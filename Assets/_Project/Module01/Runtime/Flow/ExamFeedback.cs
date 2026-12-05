using UnityEngine;

namespace RideSafe.Module01
{
    /// <summary>
    /// La X de Daniel (2026-11-24) con WrongExam_SFX al reprobar una sección. El sonido va dentro del
    /// prefab (AudioSource con PlayOnAwake), así que instanciar es todo.
    /// <para>
    /// <b>El chulito (CompleteFX) ya no sale al elegir</b> (revisión del 24-11, T6b; documento del
    /// cliente: «sin destellos ni partículas en el centro de la escena»). Elegir un EPP o registrar un
    /// punto no juzga: lo confirman el SFX neutro, la háptica y el cambio en la lista o el contador. El
    /// juicio solo aparece en «Evaluación de tus elecciones». <c>CompleteFX.prefab</c> sigue en el
    /// proyecto, sin uso en M1.
    /// </para>
    /// </summary>
    [AddComponentMenu("RideSafe/Module 01/Exam Feedback")]
    public class ExamFeedback : MonoBehaviour
    {
        [SerializeField] private Module01Experience _experience;
        [SerializeField] private Transform _camera;

        [Tooltip("El efecto de Daniel con la X y WrongExam_SFX.")]
        [SerializeField] private GameObject _cross;

        [SerializeField] private float _crossScale = .5f;
        [Tooltip("Metros delante de la cámara a los que sale la X.")]
        [SerializeField] private float _crossDistance = 1.2f;
        [SerializeField] private float _lifetime = 5f;

        /// <summary>El último efecto instanciado. Para los tests.</summary>
        public GameObject LastSpawned { get; private set; }

        private void OnEnable()
        {
            if (_experience == null) return;
            _experience.onEppFailed.AddListener(ShowCross);
            _experience.onVehicleFailed.AddListener(ShowCross);
        }

        private void OnDisable()
        {
            if (_experience == null) return;
            _experience.onEppFailed.RemoveListener(ShowCross);
            _experience.onVehicleFailed.RemoveListener(ShowCross);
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
            // En modo edición (tests) Destroy no existe: lo limpia quien lo montó.
            if (Application.isPlaying)
                Destroy(fx, _lifetime);
            LastSpawned = fx;
        }

        /// <summary>Solo para tests: las referencias y la suscripción, que en modo edición no hace OnEnable.</summary>
        public void ConfigureForTests(Module01Experience experience, Transform camera, GameObject cross)
        {
            OnDisable();
            _experience = experience;
            _camera = camera;
            _cross = cross;
            OnEnable();
        }
    }
}
