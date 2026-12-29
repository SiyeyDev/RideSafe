using System.Collections;
using RideSafe.Riding;
using UnityEngine;

namespace RideSafe.Encounters
{
    /// <summary>
    /// Los saltos entre los recorridos del M2: tras superar un evento, un fundido a negro lleva a la marca de salto de
    /// Daniel donde sigue el recorrido; si hay aviso, sale antes. Desde el 18-12 (Charlie) hay uno solo: la práctica
    /// P1 → P2 → P3 se recorre de corrido y, tras P3, solo el fundido a antes de T1, que abre la evaluación (sus
    /// eventos están cerrados mientras la práctica pasa por sus calles). Cada salto ocurre una vez.
    /// </summary>
    public class RouteJumps : MonoBehaviour
    {
        [System.Serializable]
        public class Jump
        {
            [Tooltip("Al superar este evento...")]
            public EncounterDirector After;
            [Tooltip("...se salta aquí.")]
            public Transform To;
            [Tooltip("Aviso antes del salto (vacío: sin aviso).")]
            public string NoticeTag, NoticeTitle, NoticeBody, NoticeButton;
            [Tooltip("Eventos que se abren al llegar (la evaluación).")]
            public EncounterDirector[] Unlock = System.Array.Empty<EncounterDirector>();
        }

        [SerializeField] private MonoBehaviour _vehicleBehaviour;
        [SerializeField] private FreezeOverlay _presenter;
        [SerializeField] private Jump[] _jumps = System.Array.Empty<Jump>();
        [Tooltip("Segundos tras superar el evento: deja leer su confirmación y despejar el cruce.")]
        [SerializeField] private float _afterPassed = 3f;

        private IRideVehicle _vehicle;
        private bool[] _done = System.Array.Empty<bool>();
        private Coroutine _running;

        /// <summary>Saltos ya hechos.</summary>
        public int Done => System.Array.FindAll(_done, d => d).Length;

        /// <summary>Repetir el módulo: los saltos vuelven a esperar.</summary>
        public void Restart()
        {
            if (_running != null)
                StopCoroutine(_running);
            _running = null;
            _done = new bool[_jumps.Length];
            _presenter.Blackout = false;
        }

        private void Awake()
        {
            _vehicle = _vehicleBehaviour as IRideVehicle;
            _done = new bool[_jumps.Length];
        }

        private void Update()
        {
            if (_running != null)
                return;
            for (int i = 0; i < _jumps.Length; i++)
            {
                EncounterDirector after = _jumps[i].After;
                if (!_done[i] && after.Run != null && after.Run.Phase == EncounterPhase.Passed)
                {
                    _done[i] = true;
                    _running = StartCoroutine(Run(_jumps[i]));
                    return;
                }
            }
        }

        private IEnumerator Run(Jump jump)
        {
            yield return new WaitForSeconds(_afterPassed);
            while (_presenter.Visible || _presenter.Confirming)
                yield return null;
            if (!string.IsNullOrEmpty(jump.NoticeTitle))
            {
                Time.timeScale = 0f;
                _presenter.ShowNotice(jump.NoticeTag, jump.NoticeTitle, jump.NoticeBody, jump.NoticeButton);
                _presenter.Speak("Evaluation_Start");
                while (!_presenter.ConfirmPressed)
                    yield return null;
                _presenter.Hide();
                Time.timeScale = 1f;
            }
            _presenter.Blackout = true;
            while (!_presenter.BlackedOut)
                yield return null;
            _vehicle.PlaceAt(new Pose(jump.To.position, jump.To.rotation));
            foreach (EncounterDirector director in jump.Unlock)
                director.Unlock();
            yield return new WaitForSecondsRealtime(0.2f);
            _presenter.Blackout = false;
            _running = null;
        }
    }
}
