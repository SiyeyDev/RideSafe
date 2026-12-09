using System.Collections.Generic;
using RideSafe.Riding;
using RideSafe.UI;
using UnityEngine;

namespace RideSafe.Encounters
{
    /// <summary>
    /// Cierre del módulo, como el del M1: al superar el último evento del recorrido la escena se detiene y sale el
    /// resumen de la evaluación (una fila por conducta crítica, aprobada o no según el <b>primer intento</b> del evento
    /// de evaluación que la demuestra) y después la tarjeta final. Si no aprobó, repite el módulo: todos los eventos se
    /// reinician y vuelve al inicio (Charlie, 09-12: «si no pasa la evaluación, tiene que repetir el módulo»).
    /// </summary>
    public class ModuleClose : MonoBehaviour
    {
        /// <summary>Una conducta crítica (M2-C1…C4) y el evento de evaluación que la demuestra.</summary>
        [System.Serializable]
        public class Criterion
        {
            public string Name;
            public EncounterDirector Source;
            [Tooltip("Qué faltó, para la tarjeta de repetir.")]
            public string Missed;
        }

        public enum Step { Riding, Summary, End, Done }

        [SerializeField] private MonoBehaviour _vehicleBehaviour;
        [SerializeField] private FreezeOverlay _presenter;
        [Tooltip("El último evento del recorrido: al superarlo se cierra el módulo.")]
        [SerializeField] private EncounterDirector _last;
        [SerializeField] private EncounterDirector[] _all = System.Array.Empty<EncounterDirector>();
        [SerializeField] private Transform _restart;
        [SerializeField] private Criterion[] _criteria = System.Array.Empty<Criterion>();
        [Tooltip("Segundos tras superar el último evento: deja leer su confirmación antes del resumen.")]
        [SerializeField] private float _afterLast = 4f;

        [Header("Textos (provisionales en español; claves I2 después)")]
        [SerializeField] private string _summaryTitle = "Resultado de la evaluación";
        [SerializeField] private string _summaryPassed = "Demostraste las conductas críticas del módulo en la evaluación.";
        [SerializeField] private string _summaryFailed = "Cuenta tu primer intento en la salida comercial y en la cebra del parque.";
        [SerializeField] private string _continue = "Continuar";
        [SerializeField] private string _tag = "Módulo 2 · Evaluación";
        [SerializeField] private string _passedTitle = "Módulo 2 completado";
        [SerializeField] private string _passedButton = "Continuar al módulo 3";
        [SerializeField] private string _failedTitle = "Intentémoslo de nuevo";
        [SerializeField] private string _failedBody = "No superaste la evaluación: {0}. Repite el módulo desde el garaje y aplica lo que practicaste.";
        [SerializeField] private string _failedButton = "Repetir el módulo";

        private IRideVehicle _vehicle;
        private float _lastPassedAt = -1f;

        public Step Current { get; private set; }
        /// <summary>Resultado del último cierre; <c>null</c> mientras no se ha cerrado el módulo.</summary>
        public bool? Passed { get; private set; }

        private void Awake() => _vehicle = _vehicleBehaviour as IRideVehicle;

        private void Update()
        {
            switch (Current)
            {
                case Step.Riding:
                    if (_last.Run == null || _last.Run.Phase != EncounterPhase.Passed || _presenter.Visible)
                        return;
                    if (_lastPassedAt < 0f)
                        _lastPassedAt = Time.time;
                    else if (Time.time - _lastPassedAt >= _afterLast)
                        ShowSummary();
                    break;
                case Step.Summary:
                    if (_presenter.ConfirmPressed)
                        ShowEnd();
                    break;
                case Step.End:
                    if (_presenter.ConfirmPressed)
                        Finish();
                    break;
            }
        }

        private void ShowSummary()
        {
            Time.timeScale = 0f;
            var rows = new List<ComparisonEntry>();
            bool passed = true;
            foreach (Criterion criterion in _criteria)
            {
                bool ok = criterion.Source.FirstAttempt == true;
                passed &= ok;
                rows.Add(new ComparisonEntry(ok ? ItemStatus.Selected : ItemStatus.NotSuited, criterion.Name));
            }
            Passed = passed;
            _presenter.ShowSummary(_summaryTitle, passed ? _summaryPassed : _summaryFailed, rows, _continue);
            Current = Step.Summary;
        }

        private void ShowEnd()
        {
            _presenter.Hide();
            if (Passed == true)
            {
                _presenter.ShowEnd(null, _passedTitle, null, _passedButton, true);
                _presenter.Speak("Module_Passed");
            }
            else
            {
                _presenter.ShowEnd(_tag, _failedTitle, string.Format(_failedBody, Missed()), _failedButton, false);
                _presenter.Speak("Module_Failed");
            }
            Current = Step.End;
        }

        private string Missed()
        {
            var missed = new List<string>();
            foreach (Criterion criterion in _criteria)
                if (criterion.Source.FirstAttempt != true && !missed.Contains(criterion.Missed))
                    missed.Add(criterion.Missed);
            return string.Join(" y ", missed);
        }

        private void Finish()
        {
            _presenter.Hide();
            Time.timeScale = 1f;
            if (Passed == true)
            {
                Current = Step.Done;
                return;
            }
            foreach (EncounterDirector director in _all)
                director.Restart();
            _vehicle.PlaceAt(new Pose(_restart.position, _restart.rotation));
            _lastPassedAt = -1f;
            Current = Step.Riding;
        }
    }
}
