using System.Collections;
using RideSafe.Riding;
using UnityEngine;

namespace RideSafe.Encounters
{
    /// <summary>
    /// Conduce un evento en el que un actor (auto o peatón) cruza el camino del alumno: lee las marcas de la ciudad
    /// por nombre, arma el evento al acercarse, suelta al actor y ajusta su ritmo para que llegue al cruce un poco
    /// antes que el alumno (así la pista siempre se ve) y congela antes del contacto. En práctica dice qué hizo y
    /// luego pasa el vídeo de cómo se hace; en evaluación solo dice «Has chocado» (Esteban, 15-12). Al terminar,
    /// vuelve al checkpoint y reinicia al actor.
    /// </summary>
    public class EncounterDirector : MonoBehaviour
    {
        private const float RiderRadius = 0.6f;
        private const float RiderNoseOffset = 0.3f;
        private const float ConflictRadius = 4f;
        /// <summary>Más allá de la distancia de armado por este factor, el evento se desarma.</summary>
        private const float DisarmFactor = 1.5f;
        private const float ForecastExtraSeconds = 1f;
        private const float ForecastStep = 0.05f;

        [Header("Escena")]
        [SerializeField] private MonoBehaviour _vehicleBehaviour;
        [SerializeField] private MonoBehaviour _presenterBehaviour;
        [SerializeField] private ScriptedActor _actor;
        [SerializeField] private GameObject _actorModel;
        [Tooltip("Otro cuerpo que va con el actor (P3: el menor). Vacío: ninguno.")]
        [SerializeField] private GameObject _companionModel;
        [SerializeField] private Vector3 _companionOffset = new Vector3(0.7f, 0f, -0.3f);
        [SerializeField] private float _companionScale = 1f;
        [SerializeField] private Transform _checkpoint;

        [Header("Marcas de Daniel")]
        [SerializeField] private string _waitMark = "P2_Espera_AntesDeLaT";
        [SerializeField] private string _conflictMark = "P2_Conflicto_GiroIzquierda_T";
        [SerializeField] private string _actorMark = "P2_Actor_AutoDeFrente";

        [Header("Evento (valores de prototipo)")]
        [SerializeField] private RunMode _mode = RunMode.Training;
        [SerializeField] private EncounterFeedbackSO _feedback;
        [SerializeField] private string _accidentMessage = "Has chocado";
        [Tooltip("Práctica: vídeo de cómo se hace, tras la retroalimentación. Vacío: aviso de vídeo provisional.")]
        [SerializeField] private UnityEngine.Video.VideoClip _video;
        [SerializeField] private string _videoTitle = "Mira cómo hacerlo";
        [SerializeField] private float _actorSpeed = 7f;
        [Tooltip("Esquina de la trayectoria del actor, desde la marca de conflicto y en su marco.")]
        [SerializeField] private Vector3 _cornerOffset = new Vector3(-6.4f, 0f, 0f);
        [Tooltip("Final de la trayectoria, desde la esquina y en el marco de la marca de conflicto.")]
        [SerializeField] private Vector3 _exitOffset = new Vector3(30f, 0f, 0f);
        [SerializeField] private float _turnRadius = 6f;
        [Tooltip("Metros que el actor arranca ya avanzado desde su marca hacia la esquina.")]
        [SerializeField] private float _startOffset;
        [SerializeField] private float _armDistance = 50f;
        [Tooltip("Segundos que el auto llega al cruce antes que el alumno.")]
        [SerializeField] private float _cueLead = 0.3f;
        [Tooltip("Si el alumno está así de cerca de la espera, el auto sale aunque vaya despacio.")]
        [SerializeField] private float _minGoDistance = 12f;
        [Tooltip("Medir esa distancia desde la marca de conflicto: con la espera entre el inicio y el conflicto (P1), " +
                 "separa al que ya se asomó del que sigue en el garaje.")]
        [SerializeField] private bool _goFromConflict;
        [SerializeField] private float _freezeAtSeconds = 0.6f;
        [Tooltip("Frenada máxima del vehículo (m/s²): con ella se decide si el alumno aún puede parar a tiempo.")]
        [SerializeField] private float _brakeDeceleration = 4f;
        [Tooltip("Segundos de espera a que aparezcan las marcas de la ciudad antes de dar el evento por roto.")]
        [SerializeField] private float _marksTimeout = 60f;
        [Tooltip("Velocidades entre las que el auto se ajusta para llegar al cruce a la vez que el alumno.")]
        [SerializeField] private Vector2 _actorSpeedRange = new Vector2(4f, 12f);
        [Tooltip("Metros antes del cruce a partir de los que el auto ya no ajusta su velocidad.")]
        [SerializeField] private float _commitDistance = 10f;
        [Tooltip("Metros más allá del cruce a los que el actor ya lo despejó (la cola de un auto, un peatón).")]
        [SerializeField] private float _clearDistance = 6f;
        [Tooltip("Solo congela con el alumno ya pasada la marca de conflicto (T1: el borde de la calle). Si no, en cuanto el contacto es inevitable.")]
        [SerializeField] private bool _freezePastConflictOnly;
        [Tooltip("Metros más allá de la marca de conflicto donde está esa línea (T1: el bordillo, 1 m después del punto de observación).")]
        [SerializeField] private float _freezeLineOffset;
        [Tooltip("Prefijo de su locución (T1 → T1_Feedback, T1_WellDone). Vacío: sin voz propia.")]
        [SerializeField] private string _voice;
        [Tooltip("Solo es error que el actor toque al alumno de verdad: no se congela por prever el choque, y cruzar " +
                 "antes que él sin tocarlo no es fallo (P1, Charlie 18-12).")]
        [SerializeField] private bool _contactOnly;
        [Tooltip("No se arma hasta que se abre (Unlock): la evaluación, porque la práctica pasa por sus calles (18-12).")]
        [SerializeField] private bool _startsLocked;

        [Header("Reglas")]
        [Tooltip("Líneas antes de las que hay que detenerse (p. ej. la acera al salir del garaje), con su retroalimentación.")]
        [SerializeField] private StopLine[] _stopLines = System.Array.Empty<StopLine>();
        [SerializeField] private float _stoppedSpeed = 0.3f;
        [SerializeField] private float _stopWithin = 2.5f;

        /// <summary>Una línea de parada obligatoria: marca de Daniel por la que pasa y qué se explica si no se para.</summary>
        [System.Serializable]
        public class StopLine
        {
            public string Mark;
            public EncounterFeedbackSO Feedback;
        }

        private IRideVehicle _vehicle;
        private IEncounterPresenter _presenter;
        private Transform _wait;
        private Transform _conflict;
        private StopBeforeLine[] _lines = System.Array.Empty<StopBeforeLine>();
        private bool _actorCleared;
        private Vector3 _crossing;
        private bool _yielded = true;
        private bool _watching;

        public EncounterRun Run { get; private set; }
        /// <summary>Dónde espera el alumno; antes de cargar la ciudad, <c>null</c>.</summary>
        public Vector3? WaitPosition => _wait != null ? _wait.position : (Vector3?)null;
        public bool Ready { get; private set; }
        public ScriptedActor Actor => _actor;
        public RunMode Mode => _mode;

        /// <summary>
        /// Cómo salió el primer intento: <c>true</c> si se superó cediendo, <c>false</c> si congeló o cruzó antes que el
        /// actor, <c>null</c> si aún no se ha hecho. En evaluación es lo único que califica (narrativa v2.5 §5.11).
        /// </summary>
        public bool? FirstAttempt { get; private set; }

        /// <summary>Cerrado no se arma aunque el alumno pase por su espera (la evaluación durante la práctica).</summary>
        public bool Locked { get; private set; }

        /// <summary>Abre el evento: desde ahora se arma al acercarse (RouteJumps, al llegar a la evaluación).</summary>
        public void Unlock() => Locked = false;

        /// <summary>Repetir el módulo: el evento vuelve a esperar al alumno y olvida el primer intento.</summary>
        public void Restart()
        {
            Disarm();
            FirstAttempt = null;
            Locked = _startsLocked;
        }

        private void Awake()
        {
            Locked = _startsLocked;
            _vehicle = _vehicleBehaviour as IRideVehicle;
            _presenter = _presenterBehaviour as IEncounterPresenter;
            Run = new EncounterRun(_mode, _freezeAtSeconds);
            if (_vehicle == null || _presenter == null || _actor == null || _checkpoint == null)
            {
                Debug.LogError("[Encounters] " + name + ": falta el vehículo, el presentador, el actor o el checkpoint. Evento desactivado.");
                enabled = false;
                return;
            }
            _actor.Finished += () => _actorCleared = true;
            Run.PhaseChanged += Confirm;
            Run.PhaseChanged += phase => Debug.Log("[Encounters] " + name + " → " + phase);
        }

        /// <summary>
        /// En entrenamiento, superar el evento se confirma (el GDD: «una confirmación breve»), pero solo si el alumno
        /// de verdad cedió: si cruzó antes que el actor, no se le felicita. En evaluación, nunca.
        /// </summary>
        private void Confirm(EncounterPhase phase)
        {
            if (phase == EncounterPhase.Passed && FirstAttempt == null)
                FirstAttempt = _yielded;
            if (phase == EncounterPhase.Passed && _yielded && Run.Mode == RunMode.Training && _feedback != null
                && !string.IsNullOrEmpty(_feedback.WellDone))
            {
                _presenter.ShowConfirmation(_feedback.WellDone);
                _presenter.Speak(_voice + "_WellDone");
            }
        }

        private IEnumerator Start()
        {
            Transform actor = null;
            float giveUp = Time.realtimeSinceStartup + _marksTimeout;
            while (_wait == null || _conflict == null || actor == null)
            {
                if (Time.realtimeSinceStartup > giveUp)
                {
                    Debug.LogError("[Encounters] " + name + ": no aparecen las marcas " + Missing(actor)
                                   + " en la ciudad. Evento desactivado.");
                    enabled = false;
                    yield break;
                }
                _wait = Find(_waitMark);
                _conflict = Find(_conflictMark);
                actor = Find(_actorMark);
                yield return new WaitForSecondsRealtime(0.5f);
            }
            _actor.Configure(BuildPath(actor.position), _actorSpeed, _actorModel, _companionModel, _companionOffset, _companionScale);
            _crossing = _actor.NearestPoint(_conflict.position); // donde la trayectoria del actor corta la del alumno
            _lines = BuildStopLines();
            RouteMarks.HideDebugMarks();
            Ready = true;
        }

        private void Update()
        {
            if (!Ready || _vehicle == null)
                return;
            if (_presenter.Visible)
            {
                // La pantalla gris es de todos los eventos: solo reanuda el que congeló.
                if (Run.Phase == EncounterPhase.Frozen && _presenter.ConfirmPressed)
                {
                    // Práctica: tras qué hizo, el vídeo de cómo se hace; después, al checkpoint.
                    if (Run.Mode == RunMode.Training && !_watching)
                    {
                        _watching = true;
                        _presenter.ShowVideo(_videoTitle, _video);
                    }
                    else
                        Resume();
                }
                return;
            }

            Pose pose = _vehicle.Pose;
            Vector3 forward = pose.rotation * Vector3.forward;
            bool live = Run.Phase == EncounterPhase.Approach || Run.Phase == EncounterPhase.Cue || Run.Phase == EncounterPhase.Conflict;
            if (live && Planar(pose.position, _wait.position) > _armDistance * DisarmFactor)
            {
                Disarm(); // el alumno se fue (otro checkpoint, otro tramo): el evento vuelve a esperarlo
                return;
            }
            if (Run.Phase != EncounterPhase.Idle && BrokenStopLine(pose.position) is EncounterFeedbackSO broken)
            {
                if (Run.BreakRule())
                    Freeze(broken);
                return;
            }
            switch (Run.Phase)
            {
                case EncounterPhase.Idle:
                    if (!Locked && Planar(pose.position, _wait.position) <= _armDistance && Ahead(pose.position))
                        Run.Arm();
                    break;
                case EncounterPhase.Approach:
                    if (ShouldRelease(pose.position))
                    {
                        _actor.Go();
                        Run.CueShown();
                    }
                    break;
                case EncounterPhase.Cue:
                case EncounterPhase.Conflict:
                    Rendezvous(pose.position);
                    Run.ActorInConflict(Planar(_actor.transform.position, _crossing) < ConflictRadius);
                    // Solo se congela si el contacto ya es inevitable aunque frene a fondo desde ahora (M2-C1):
                    // mientras pueda parar a tiempo, no se le interrumpe.
                    Vector3 nose = pose.position + forward * RiderNoseOffset;
                    float contact = _contactOnly
                        ? (PathForecast.Touching(_actor, new Vector2(nose.x, nose.z), RiderRadius)
                           || PathForecast.Touching(_actor, new Vector2(pose.position.x, pose.position.z), RiderRadius) ? 0f : float.PositiveInfinity)
                        : PathForecast.UnavoidableContact(_actor, new Vector2(nose.x, nose.z),
                            new Vector2(forward.x, forward.z).normalized, _vehicle.Speed, RiderRadius, _brakeDeceleration,
                            ForecastExtraSeconds, ForecastStep);
                    // T1: el evento es llegar a la calle (Charlie, 09-12): antes del borde no se congela aunque ya no pueda parar.
                    Vector3 along = Vector3.ProjectOnPlane(_conflict.position - _wait.position, Vector3.up).normalized;
                    if (_freezePastConflictOnly && Approach.IsBefore(nose, _conflict.position + along * _freezeLineOffset, along))
                        contact = float.PositiveInfinity;
                    if (Run.Tick(float.IsPositiveInfinity(contact) ? contact : 0f))
                    {
                        Freeze(_feedback);
                        break;
                    }
                    // Ya pasó la cola: el alumno puede seguir. El evento se supera cuando, además, el alumno ya
                    // cruzó sus líneas de parada (si espera dentro del garaje, la acera aún está por juzgar).
                    if (!_actorCleared && _actor.DistanceTo(_crossing) <= 0f
                        && Planar(_actor.transform.position, _crossing) > _clearDistance)
                    {
                        _actorCleared = true;
                        _yielded = _contactOnly || Approach.IsBefore(pose.position, _crossing, _conflict.position - _wait.position);
                    }
                    if (_actorCleared && AllStopLinesJudged())
                        Run.ActorCleared();
                    break;
            }
        }

        private bool ShouldRelease(Vector3 rider)
        {
            float carEta = _actor.DistanceTo(_crossing) / _actorSpeed;
            float riderEta = Planar(rider, _crossing) / Mathf.Max(_vehicle.Speed, 0.5f);
            return riderEta <= carEta + _cueLead
                   || Planar(rider, (_goFromConflict ? _conflict : _wait).position) <= _minGoDistance;
        }

        /// <summary>
        /// Hasta comprometerse con el giro, el auto ajusta su velocidad para llegar al cruce <see cref="_cueLead"/>
        /// antes que el alumno: así la pista aparece igual vaya rápido o despacio. Si el alumno cede, el auto
        /// sigue a la mínima y pasa.
        /// </summary>
        private void Rendezvous(Vector3 rider)
        {
            float carLeft = _actor.DistanceTo(_crossing);
            if (carLeft <= _commitDistance)
                return;
            float riderEta = Planar(rider, _crossing) / Mathf.Max(_vehicle.Speed, 0.5f);
            _actor.SetSpeed(Mathf.Clamp(carLeft / Mathf.Max(riderEta - _cueLead, 0.3f), _actorSpeedRange.x, _actorSpeedRange.y));
        }

        private void Freeze(EncounterFeedbackSO feedback)
        {
            Time.timeScale = 0f;
            if (FirstAttempt == null)
                FirstAttempt = false;
            Debug.Log("[Encounters] " + name + " congela (" + (feedback != null ? feedback.Key : "accidente") + "): alumno "
                      + _vehicle.Pose.position.ToString("F1") + " a " + _vehicle.Speed.ToString("F1") + " m/s, actor "
                      + _actor.transform.position.ToString("F1"));
            // La voz es una sola para toda la práctica; lo que cambia por evento es el texto y el vídeo (Charlie, 15-12).
            if (Run.Mode == RunMode.Training && feedback != null)
            {
                _presenter.ShowTrainingFeedback(feedback.WhatYouDid);
                _presenter.Speak("Practice_Failed");
            }
            else
            {
                _presenter.ShowAccident(_accidentMessage);
                _presenter.Speak("Crashed");
            }
        }

        private void Resume()
        {
            _watching = false;
            _presenter.Hide();
            Time.timeScale = 1f;
            _vehicle.PlaceAt(new Pose(_checkpoint.position, _checkpoint.rotation));
            Disarm();
        }

        /// <summary>El actor vuelve a su inicio y el evento a esperar al alumno, como si no hubiera empezado.</summary>
        private void Disarm()
        {
            _actor.ResetToStart();
            _actor.SetSpeedNow(_actorSpeed);
            foreach (StopBeforeLine line in _lines)
                line?.Reset();
            _actorCleared = false;
            _yielded = true;
            Run.Reset();
        }

        private bool AllStopLinesJudged()
        {
            foreach (StopBeforeLine line in _lines)
                if (line != null && !line.Judged)
                    return false;
            return true;
        }

        /// <summary>La retroalimentación de la primera línea de parada que el alumno acaba de cruzar sin detenerse.</summary>
        private EncounterFeedbackSO BrokenStopLine(Vector3 rider)
        {
            var position = new Vector2(rider.x, rider.z);
            for (int i = 0; i < _lines.Length; i++)
                if (_lines[i] != null && _lines[i].Observe(position, _vehicle.Speed))
                    return _stopLines[i].Feedback;
            return null;
        }

        /// <summary>Cada línea pasa por su marca y se cruza en el sentido de la espera hacia el conflicto.</summary>
        private StopBeforeLine[] BuildStopLines()
        {
            var lines = new StopBeforeLine[_stopLines.Length];
            Vector3 along = Vector3.ProjectOnPlane(_conflict.position - _wait.position, Vector3.up).normalized;
            for (int i = 0; i < _stopLines.Length; i++)
            {
                Transform mark = Find(_stopLines[i].Mark);
                if (mark == null)
                {
                    Debug.LogError("[Encounters] " + name + ": falta la marca de parada " + _stopLines[i].Mark);
                    continue;
                }
                lines[i] = new StopBeforeLine(new Vector2(mark.position.x, mark.position.z), new Vector2(along.x, along.z),
                    _stoppedSpeed, _stopWithin);
            }
            return lines;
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
            Vector3 start = actor + Vector3.ClampMagnitude(Vector3.ProjectOnPlane(corner - actor, Vector3.up), _startOffset);
            Vector3[] path = TurnPath.Build(new Vector3(start.x, y, start.z), new Vector3(corner.x, y, corner.z),
                new Vector3(end.x, y, end.z), _turnRadius);
            OnGround(path, y);
            return path;
        }


        private string Missing(Transform actor)
        {
            var missing = new System.Collections.Generic.List<string>();
            if (_wait == null) missing.Add(_waitMark);
            if (_conflict == null) missing.Add(_conflictMark);
            if (actor == null) missing.Add(_actorMark);
            return string.Join(", ", missing);
        }

        /// <summary>Cada punto apoyado en lo que haya debajo (calzada, acera, meseta); si no hay nada, a la altura de la vía.</summary>
        private static void OnGround(Vector3[] path, float fallback)
        {
            for (int i = 0; i < path.Length; i++)
            {
                Vector3 p = path[i];
                // El impacto más bajo es el suelo: arriba puede haber techos de autos estacionados, copas o farolas.
                float ground = float.MaxValue;
                foreach (RaycastHit hit in Physics.RaycastAll(p + Vector3.up * 1.5f, Vector3.down, 3f))
                    ground = Mathf.Min(ground, hit.point.y);
                path[i].y = ground < float.MaxValue ? ground : fallback;
            }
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
