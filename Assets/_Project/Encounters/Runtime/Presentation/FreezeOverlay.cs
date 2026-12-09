using System.Collections.Generic;
using RideSafe.Riding;
using RideSafe.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace RideSafe.Encounters
{
    /// <summary>
    /// La interfaz de los eventos con la línea gráfica del módulo 1 (guía de diseño aprobada por el cliente): al
    /// congelar, la vista se tiñe de gris con un velo y encima aparece la tarjeta de «Intentémoslo de nuevo» del M1
    /// —etiqueta del módulo, título, texto y botón coral— copiada de <c>PF_Module01_UI</c> al generar la escena.
    /// En evaluación, la misma tarjeta solo con «Has tenido un accidente». Acertar se confirma con la pastilla del
    /// kit, sin congelar. Todo va en un canvas en el mundo delante de la cabeza, como el del M1, así sirve igual en
    /// el visor y en la simulación de PC.
    /// <para>
    /// Se confirma manteniendo los dos frenos (las manos no sueltan el manubrio) o con Enter. El botón coral muestra
    /// la acción, como en el M1; no se pulsa con puntero.
    /// </para>
    /// </summary>
    public class FreezeOverlay : MonoBehaviour, IEncounterPresenter
    {
        private const float FadeSeconds = 0.25f;
        private const float GrayAlpha = 0.6f;
        private const float ConfirmationSeconds = 4f;
        private const float BrakeHeld = 0.8f;
        private const float HoldSeconds = 1f;
        /// <summary>Segundos mínimos de lectura antes de aceptar la confirmación (explicación / accidente).</summary>
        private const float MinReadFeedback = 3f;
        private const float MinReadAccident = 1f;
        private const float MinReadSummary = 4f;
        /// <summary>
        /// La tarjeta se queda mientras habla la voz y se cierra sola (Charlie, 09-12): al menos estos segundos, o lo
        /// que dure la locución y un respiro. Con los frenos o Enter se puede adelantar tras la lectura mínima.
        /// </summary>
        private const float AutoCloseSeconds = 10f;
        private const float AfterVoiceSeconds = 1f;
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        /// <summary>Una tarjeta del M1 copiada: sus textos y su botón.</summary>
        [System.Serializable]
        public class Card
        {
            public GameObject Root;
            public TMP_Text Tag, Title, Body, Hint, ButtonLabel;
            public Button Button;
        }

        [SerializeField] private Renderer _veil;
        [SerializeField] private MonoBehaviour _vehicleBehaviour;
        [SerializeField] private Card _feedback = new Card();
        [SerializeField] private Card _accident = new Card();
        [SerializeField] private GameObject _confirmation;
        [SerializeField] private TMP_Text _confirmationText;
        [Tooltip("Cierre del módulo: la tarjeta final del M1 (con la insignia) y el resumen «Mi elección» del M1.")]
        [SerializeField] private Card _end = new Card();
        [SerializeField] private GameObject _endAward;
        [SerializeField] private GameObject _summary;
        [SerializeField] private ComparisonView _summaryView;
        [SerializeField] private Button _summaryButton;
        [SerializeField] private TMP_Text _summaryButtonLabel;
        [SerializeField] private TMP_Text _summaryHint;

        /// <summary>Una locución: el nombre de su término M2/… y su audio en cada idioma.</summary>
        [System.Serializable]
        public class Voice
        {
            public string Name;
            public AudioClip Spanish, English;
        }

        [SerializeField] private AudioSource _voice;
        [SerializeField] private Voice[] _voices = System.Array.Empty<Voice>();
        [Tooltip("Idioma de la locución. Lo fija el idioma del alumno (I2) al empezar.")]
        [SerializeField] private bool _english;

        /// <summary>Para el vídeo de la demo: qué locución empieza (nombre del clip).</summary>
        public static event System.Action<string> VoiceStarted;

        public bool English { get => _english; set => _english = value; }

        [Header("Textos (provisionales en español; claves I2 después)")]
        [SerializeField] private string _practiceTag = "Módulo 2 · Práctica";
        [SerializeField] private string _evaluationTag = "Módulo 2 · Evaluación";
        [SerializeField] private string _retryTitle = "Intentémoslo de nuevo";
        [SerializeField] private string _retryButton = "Intentar de nuevo";
        [SerializeField] private string _continueButton = "Continuar";
        [SerializeField] private string _brakesHint = "Suelta y mantén los dos frenos para continuar";

        private MaterialPropertyBlock _properties;
        private IRideVehicle _vehicle;
        private Card _current;
        private GameObject _currentRoot;
        private List<ComparisonEntry> _summaryRows = new List<ComparisonEntry>();
        private float _shown;
        private float _held;
        private float _confirmUntil;
        private float _readUntil;
        private bool _brakesArmed;
        private float _autoCloseAt;

        public bool Visible { get; private set; }
        public bool ConfirmPressed { get; private set; }
        /// <summary>Hay una confirmación de acierto en pantalla.</summary>
        public bool Confirming { get; private set; }

        /// <summary>Lo que se lee ahora en pantalla: título y texto de la tarjeta, o la confirmación.</summary>
        public string ShownText
        {
            get
            {
                if (_summary.activeInHierarchy)
                    return string.Join("\n", SummaryLines());
                if (_current != null && _current.Root.activeInHierarchy)
                    return _current.Title.text + "\n" + (_current.Body.gameObject.activeSelf ? _current.Body.text : string.Empty);
                return _confirmation.activeInHierarchy ? _confirmationText.text : string.Empty;
            }
        }

        private void Awake()
        {
            _properties = new MaterialPropertyBlock();
            _vehicle = _vehicleBehaviour as IRideVehicle;
            foreach (Card card in new[] { _feedback, _accident, _end })
            {
                card.Root.SetActive(false);
                if (card.Button != null)
                    card.Button.onClick.AddListener(Confirm);
            }
            _summary.SetActive(false);
            _summaryButton.onClick.AddListener(Confirm);
            _confirmation.SetActive(false);
            Apply(0f);
        }

        public void ShowTrainingFeedback(string whatYouDid, string whatToDo, string why) =>
            Show(MinReadFeedback, _feedback, _practiceTag, _retryTitle,
                whatYouDid + "\n\n<b>Qué debías hacer:</b> " + whatToDo + "\n\n<b>Por qué:</b> " + why, _retryButton);

        public void ShowAccident(string message) => Show(MinReadAccident, _accident, _evaluationTag, message, null, _continueButton);

        /// <summary>
        /// Resumen de la evaluación con el panel «Mi elección» del M1: una fila por conducta crítica con su icono y
        /// la palabra de su estado (Correcto / Incorrecto, las del M1).
        /// </summary>
        public void ShowSummary(string title, string note, IList<ComparisonEntry> rows, string button)
        {
            _summaryRows = new List<ComparisonEntry>(rows);
            _current = null;
            Show(MinReadSummary, _summary);
            _summary.SetActive(true); // como en el M1: primero se muestra y luego se llena; apagado, la lista mide 0
            _summaryView.SetSingleList(title, note, rows);
            _summaryButtonLabel.text = button;
            _summaryHint.text = _brakesHint;
        }

        /// <summary>Tarjeta final del módulo: aprobado (con la insignia del M1) o repetir.</summary>
        public void ShowEnd(string tag, string title, string body, string button, bool award)
        {
            Show(MinReadFeedback, _end, tag, title, body, button);
            _end.Tag.gameObject.SetActive(!string.IsNullOrEmpty(tag));
            // El punto coral es parte de la etiqueta: sin ella se queda suelto sobre el título (como en el M1).
            Transform dot = _end.Tag.transform.parent.Find("ModuleDot");
            if (dot != null)
                dot.gameObject.SetActive(!string.IsNullOrEmpty(tag));
            if (_endAward != null)
                _endAward.SetActive(award);
        }

        private IEnumerable<string> SummaryLines()
        {
            foreach (ComparisonEntry entry in _summaryRows)
                yield return (entry.Status == ItemStatus.Selected ? "OK " : "NO ") + entry.Title;
        }

        public void Speak(string voice)
        {
            Voice line = System.Array.Find(_voices, v => v.Name == voice);
            AudioClip clip = line == null ? null : (_english ? line.English : line.Spanish);
            if (clip == null || _voice == null)
                return;
            _voice.Stop();
            _voice.clip = clip;
            _voice.Play();
            VoiceStarted?.Invoke(clip.name);
            float until = Time.unscaledTime + clip.length + AfterVoiceSeconds;
            if (Visible)
                _autoCloseAt = Mathf.Max(_autoCloseAt, until);
            else if (Confirming)
                _confirmUntil = Mathf.Max(_confirmUntil, until);
        }

        public void ShowConfirmation(string message)
        {
            if (Visible)
                return;
            _confirmationText.text = message;
            Confirming = true;
            _confirmUntil = Time.unscaledTime + ConfirmationSeconds;
        }

        public void Hide()
        {
            if (_voice != null)
                _voice.Stop();
            if (_currentRoot != null)
                _currentRoot.SetActive(false);
            Visible = false;
            ConfirmPressed = false;
        }

        /// <summary>Para pruebas y el facilitador: confirma sin frenos ni teclado.</summary>
        public void Confirm()
        {
            if (Visible)
                ConfirmPressed = true;
        }

        private void Show(float minRead, Card card, string tag, string title, string body, string button)
        {
            _current = card;
            card.Tag.text = tag;
            card.Title.text = title;
            if (card.Body != null)
            {
                card.Body.text = body ?? string.Empty;
                card.Body.gameObject.SetActive(!string.IsNullOrEmpty(body));
            }
            card.ButtonLabel.text = button;
            card.Hint.text = _brakesHint;
            Show(minRead, card.Root);
        }

        private void Show(float minRead, GameObject root)
        {
            Confirming = false;
            if (_currentRoot != null && _currentRoot != root)
                _currentRoot.SetActive(false);
            _currentRoot = root;
            root.SetActive(true); // ya, no en el próximo Update: quien la muestra (evento, cierre) puede ir antes
            Visible = true;
            ConfirmPressed = false;
            _held = 0f;
            _readUntil = Time.unscaledTime + minRead;
            _autoCloseAt = Time.unscaledTime + AutoCloseSeconds;
            _brakesArmed = false; // quien frenó al ver el peligro tiene que soltar antes: si no, se saltaría la explicación
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (Confirming && Time.unscaledTime >= _confirmUntil)
                Confirming = false;
            _shown = Mathf.MoveTowards(_shown, Visible ? 1f : 0f, dt / FadeSeconds);
            Apply(_shown);
            if (!Visible || _shown < 1f)
                return;
            bool brakes = _vehicle != null && _vehicle.FrontBrake >= BrakeHeld && _vehicle.RearBrake >= BrakeHeld;
            _brakesArmed |= !brakes;
            brakes &= _brakesArmed && Time.unscaledTime >= _readUntil;
            _held = brakes ? _held + dt : 0f;
            bool enter = Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame && Time.unscaledTime >= _readUntil;
            ConfirmPressed |= enter || _held >= HoldSeconds || Time.unscaledTime >= _autoCloseAt;
        }

        private void Apply(float amount)
        {
            _veil.enabled = amount > 0f;
            _veil.GetPropertyBlock(_properties);
            _properties.SetColor(ColorId, new Color(0.45f, 0.45f, 0.45f, GrayAlpha * amount));
            _veil.SetPropertyBlock(_properties);
            if (_currentRoot != null)
                _currentRoot.SetActive(Visible); // la tarjeta está desde el primer instante; el velo funde detrás
            _confirmation.SetActive(Confirming && !Visible);
        }
    }
}
