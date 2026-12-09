using System.Collections;
using RideSafe.Riding;
using UnityEngine;

namespace RideSafe.Encounters
{
    /// <summary>
    /// Conduce un evento de auto que cruza el camino del alumno: lee las marcas de la ciudad por nombre, arma el
    /// evento al acercarse, suelta el auto para que llegue al cruce un poco antes que el alumno (así la pista
    /// siempre se ve) y congela antes del contacto. Al confirmar, vuelve al checkpoint y reinicia el auto.
    /// </summary>
    public class EncounterDirector : MonoBehaviour
    {
        private const float RiderRadius = 0.6f;
        private const float RiderNoseOffset = 0.3f;
        private const float ConflictRadius = 4f;

        [Header("Escena")]
        [SerializeField] private MonoBehaviour _vehicleBehaviour;
        [SerializeField] private MonoBehaviour _presenterBehaviour;
        [SerializeField] private ScriptedCar _car;
        [SerializeField] private GameObject _carModel;
        [SerializeField] private Transform _checkpoint;

        [Header("Marcas de Daniel")]
        [SerializeField] private string _waitMark = "P2_Espera_AntesDeLaT";
        [SerializeField] private string _conflictMark = "P2_Conflicto_GiroIzquierda_T";
        [SerializeField] private string _actorMark = "P2_Actor_AutoDeFrente";

        [Header("Evento (valores de prototipo)")]
        [SerializeField] private RunMode _mode = RunMode.Training;
        [SerializeField] private EncounterFeedbackSO _feedback;
        [SerializeField] private string _accidentMessage = "Has tenido un accidente";
        [SerializeField] private float _carSpeed = 7f;
        [Tooltip("Esquina de la trayectoria del actor, desde la marca de conflicto y en su marco.")]
        [SerializeField] private Vector3 _cornerOffset = new Vector3(-6.4f, 0f, 0f);
        [Tooltip("Final de la trayectoria, desde la esquina y en el marco de la marca de conflicto.")]
        [SerializeField] private Vector3 _exitOffset = new Vector3(30f, 0f, 0f);
        [SerializeField] private float _turnRadius = 6f;
        [SerializeField] private float _armDistance = 50f;
        [Tooltip("Segundos que el auto llega al cruce antes que el alumno.")]
        [SerializeField] private float _cueLead = 0.3f;
        [Tooltip("Si el alumno está así de cerca de la espera, el auto sale aunque vaya despacio.")]
        [SerializeField] private float _minGoDistance = 12f;
        [SerializeField] private float _freezeAtSeconds = 0.6f;
        [Tooltip("Velocidades entre las que el auto se ajusta para llegar al cruce a la vez que el alumno.")]
        [SerializeField] private Vector2 _carSpeedRange = new Vector2(4f, 12f);
        [Tooltip("Metros antes del cruce a partir de los que el auto ya no ajusta su velocidad.")]
        [SerializeField] private float _commitDistance = 10f;

        private IRideVehicle _vehicle;
        private IEncounterPresenter _presenter;
        private Transform _wait;
        private Transform _conflict;

        public EncounterRun Run { get; private set; }
        public bool Ready { get; private set; }
        public ScriptedCar Car => _car;

        private void Awake()
        {
            _vehicle = _vehicleBehaviour as IRideVehicle;
            _presenter = _presenterBehaviour as IEncounterPresenter;
            Run = new EncounterRun(_mode, _freezeAtSeconds);
            _car.Finished += () => Run.ActorCleared();
        }

        private IEnumerator Start()
        {
            Transform actor = null;
            while (_wait == null || _conflict == null || actor == null)
            {
                _wait = Find(_waitMark);
                _conflict = Find(_conflictMark);
                actor = Find(_actorMark);
                yield return new WaitForSecondsRealtime(0.5f);
            }
            _car.Configure(BuildPath(actor.position), _carSpeed, _carModel);
            RouteMarks.HideDebugMarks();
            Ready = true;
        }

        private void Update()
        {
            if (!Ready || _vehicle == null)
                return;
            if (_presenter.Visible)
            {
                if (_presenter.ConfirmPressed)
                    Resume();
                return;
            }

            Pose pose = _vehicle.Pose;
            Vector3 forward = pose.rotation * Vector3.forward;
            switch (Run.Phase)
            {
                case EncounterPhase.Idle:
                    if (Planar(pose.position, _wait.position) <= _armDistance && Ahead(pose.position))
                        Run.Arm();
                    break;
                case EncounterPhase.Approach:
                    if (ShouldRelease(pose.position))
                    {
                        _car.Go();
                        Run.CueShown();
                    }
                    break;
                case EncounterPhase.Cue:
                case EncounterPhase.Conflict:
                    Rendezvous(pose.position);
                    Run.ActorInConflict(Planar(_car.transform.position, _conflict.position) < ConflictRadius);
                    var rider = Mover.FromWorld(pose.position + forward * RiderNoseOffset, forward * _vehicle.Speed, RiderRadius);
                    float ttc = Mathf.Min(CollisionForecast.TimeToContact(rider, _car.Front),
                        CollisionForecast.TimeToContact(rider, _car.Rear));
                    if (Run.Tick(ttc))
                        Freeze();
                    break;
            }
        }

        private bool ShouldRelease(Vector3 rider)
        {
            float carEta = _car.DistanceTo(_conflict.position) / _carSpeed;
            float riderEta = Planar(rider, _conflict.position) / Mathf.Max(_vehicle.Speed, 0.5f);
            return riderEta <= carEta + _cueLead || Planar(rider, _wait.position) <= _minGoDistance;
        }

        /// <summary>
        /// Hasta comprometerse con el giro, el auto ajusta su velocidad para llegar al cruce <see cref="_cueLead"/>
        /// antes que el alumno: así la pista aparece igual vaya rápido o despacio. Si el alumno cede, el auto
        /// sigue a la mínima y pasa.
        /// </summary>
        private void Rendezvous(Vector3 rider)
        {
            float carLeft = _car.DistanceTo(_conflict.position);
            if (carLeft <= _commitDistance)
                return;
            float riderEta = Planar(rider, _conflict.position) / Mathf.Max(_vehicle.Speed, 0.5f);
            _car.SetSpeed(Mathf.Clamp(carLeft / Mathf.Max(riderEta - _cueLead, 0.3f), _carSpeedRange.x, _carSpeedRange.y));
        }

        private void Freeze()
        {
            Time.timeScale = 0f;
            if (Run.Mode == RunMode.Training && _feedback != null)
                _presenter.ShowTrainingFeedback(_feedback.WhatYouDid, _feedback.WhatToDo, _feedback.Why);
            else
                _presenter.ShowAccident(_accidentMessage);
        }

        private void Resume()
        {
            _presenter.Hide();
            Time.timeScale = 1f;
            _vehicle.PlaceAt(new Pose(_checkpoint.position, _checkpoint.rotation));
            _car.ResetToStart();
            _car.SetSpeed(_carSpeed);
            Run.Reset();
        }

        /// <summary>
        /// Desde la marca del actor hasta la esquina, que se dobla redondeada, y hasta la salida. Esquina y salida
        /// van en el marco de la marca de conflicto, así valen igual en el tramo A y en el B (girado 90°).
        /// </summary>
        private Vector3[] BuildPath(Vector3 actor)
        {
            float y = _checkpoint.position.y; // la calzada, no la altura de la esfera
            Quaternion frame = Quaternion.Euler(0f, _conflict.eulerAngles.y, 0f);
            Vector3 corner = _conflict.position + frame * _cornerOffset;
            Vector3 end = corner + frame * _exitOffset;
            return TurnPath.Build(new Vector3(actor.x, y, actor.z), new Vector3(corner.x, y, corner.z),
                new Vector3(end.x, y, end.z), _turnRadius);
        }

        private bool Ahead(Vector3 rider) => Vector3.Dot(_wait.position - rider, _wait.position - _checkpoint.position) > 0f;

        private static float Planar(Vector3 a, Vector3 b) => Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));

        private static Transform Find(string name)
        {
            GameObject found = GameObject.Find(name);
            return found != null ? found.transform : null;
        }
    }
}
