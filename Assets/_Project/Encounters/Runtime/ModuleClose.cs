using System.Collections.Generic;
using RideSafe.Riding;
using UnityEngine;
using UnityEngine.Video;

namespace RideSafe.Encounters
{
    /// <summary>
    /// Cierre del módulo, en el orden del M1 (Charlie, 15-12): al superar el último evento de la evaluación la escena
    /// se detiene y salen las insignias conseguidas, después el vídeo de la evaluación y al final «aprobaste» o «no
    /// aprobaste». Cuenta el <b>primer intento</b> de cada evento. Si no aprobó, repite el módulo desde el garaje
    /// (Charlie, 09-12).
    /// </summary>
    public class ModuleClose : MonoBehaviour
    {
        /// <summary>
        /// Una insignia: una situación de la práctica y la parecida de la evaluación. Media si sale bien una, llena si
        /// las dos, gris si ninguna (Esteban, 15-12).
        /// </summary>
        [System.Serializable]
        public class Badge
        {
            public string Name;
            [Tooltip("La de Cindy, en color. La pone M02RouteBuild desde Module02/Art/Badges.")]
            public Sprite Image;
            [Tooltip("La misma en gris (lo que falta). Vacía: la de color teñida de gris.")]
            public Sprite Gray;
            public EncounterDirector Practice;
            public EncounterDirector Evaluation;

            public float Fill => (Practice != null && Practice.FirstAttempt == true ? 0.5f : 0f)
                                 + (Evaluation != null && Evaluation.FirstAttempt == true ? 0.5f : 0f);
        }

        public enum Step { Riding, Badges, Video, End, Done }

        [SerializeField] private MonoBehaviour _vehicleBehaviour;
        [SerializeField] private FreezeOverlay _presenter;
        [Tooltip("El último evento del recorrido: al superarlo se cierra el módulo.")]
        [SerializeField] private EncounterDirector _last;
        [SerializeField] private EncounterDirector[] _all = System.Array.Empty<EncounterDirector>();
        [Tooltip("Los eventos que califican: aprueba si todos salen bien al primer intento (GDD §7.2).")]
        [SerializeField] private EncounterDirector[] _evaluation = System.Array.Empty<EncounterDirector>();
        [SerializeField] private Badge[] _badges = System.Array.Empty<Badge>();
        [Tooltip("Un solo vídeo de T1 y T2. Vacío: aviso de vídeo provisional.")]
        [SerializeField] private VideoClip _evaluationVideo;
        [SerializeField] private RouteJumps _jumps;
        [SerializeField] private Transform _restart;
        [Tooltip("Segundos tras superar el último evento antes de las insignias.")]
        [SerializeField] private float _afterLast = 3f;

        [Header("Textos (provisionales en español; claves I2 después)")]
        [SerializeField] private string _badgesTitle = "Tus insignias";
        [SerializeField] private string _continue = "Continuar";
        [SerializeField] private string _tag = "Módulo 2 · Evaluación";
        [SerializeField] private string _videoTitle = "Repasa la evaluación";
        [SerializeField] private string _passedTitle = "¡Felicitaciones, aprobaste!";
        [SerializeField] private string _passedButton = "Continuar al módulo 3";
        [SerializeField] private string _failedTitle = "No aprobaste";
        [SerializeField] private string _failedBody = "Repite el módulo desde el garaje y aplica lo que practicaste.";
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
                        ShowBadges();
                    break;
                case Step.Badges:
                    if (_presenter.ConfirmPressed)
                    {
                        _presenter.Hide();
                        _presenter.ShowVideo(_videoTitle, _evaluationVideo);
                        Current = Step.Video;
                    }
                    break;
                case Step.Video:
                    if (_presenter.ConfirmPressed)
                        ShowEnd();
                    break;
                case Step.End:
                    if (_presenter.ConfirmPressed)
                        Finish();
                    break;
            }
        }

        /// <summary>0, ½ o 1 por insignia, en su orden (para la interfaz de Cindy y las pruebas).</summary>
        public float[] BadgeFills()
        {
            var fills = new float[_badges.Length];
            for (int i = 0; i < _badges.Length; i++)
                fills[i] = _badges[i].Fill;
            return fills;
        }

        private void ShowBadges()
        {
            Time.timeScale = 0f;
            bool passed = true;
            foreach (EncounterDirector director in _evaluation)
                passed &= director.FirstAttempt == true;
            Passed = passed;
            var badges = new List<FreezeOverlay.Badge>();
            foreach (Badge badge in _badges)
                badges.Add(new FreezeOverlay.Badge { Name = badge.Name, Image = badge.Image, Gray = badge.Gray, Fill = badge.Fill });
            _presenter.ShowBadges(_badgesTitle, badges, _continue);
            Current = Step.Badges;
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
                _presenter.ShowEnd(_tag, _failedTitle, _failedBody, _failedButton, false);
                _presenter.Speak("Module_Failed");
            }
            Current = Step.End;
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
            if (_jumps != null)
                _jumps.Restart();
            _vehicle.PlaceAt(new Pose(_restart.position, _restart.rotation));
            _lastPassedAt = -1f;
            Current = Step.Riding;
        }
    }
}
