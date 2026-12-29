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
    /// la acción, como en el M1; no se pulsa con puntero (los mandos van en los soportes del manubrio del cliente,
    /// 17-12): se oscurece de izquierda a derecha con los segundos que faltan para que la tarjeta se cierre sola.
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
        /// <summary>Sin vídeo todavía: lo que se deja leer el aviso de vídeo provisional.</summary>
        private const float PendingVideoSeconds = 4f;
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

        [Header("Vídeo (el panel de explicación del M1)")]
        [SerializeField] private GameObject _videoPanel;
        [SerializeField] private ExplanationView _videoView;
        [SerializeField] private TMP_Text _videoTag;
        [SerializeField] private TMP_Text _videoCaption;
        [SerializeField] private TMP_Text _videoHint;
        [SerializeField] private UnityEngine.Video.VideoPlayer _videoPlayer;
        [Tooltip("Sin clip, como el M1 (M1/VideoPlaceholder).")]
        [SerializeField] private string _videoPending = "Video provisional. El contenido educativo final está pendiente.";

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
        [SerializeField] private string _continueButton = "Continuar";
        [SerializeField] private string _brakesHint = "Suelta y mantén los dos frenos para continuar";

        private MaterialPropertyBlock _properties;
        private IRideVehicle _vehicle;
        private Card _current;
        private GameObject _currentRoot;
        private float _shown;
        private float _held;
        private float _confirmUntil;
        private float _readUntil;
        private bool _brakesArmed;
        private float _autoCloseAt;
        private float _black;
        private bool _videoPlaying;
        private string _videoTitle;
        private List<Badge> _badges = new List<Badge>();
        private float _shownAt;
        private string _buttonText;

        /// <summary>Una insignia del cierre: <see cref="Fill"/> 0, ½ o 1 (práctica y evaluación parecidas, Esteban 15-12).</summary>
        public struct Badge
        {
            public string Name;
            public Sprite Image;
            public Sprite Gray;
            public float Fill;
        }

        /// <summary>Fundido a negro para los saltos entre recorridos (sin teletransporte a la vista).</summary>
        public bool Blackout { get; set; }
        public bool BlackedOut => _black >= 1f;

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
                if (_videoPanel != null && _videoPanel.activeInHierarchy)
                    return _videoTitle + "\n" + _videoCaption.text;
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
            if (_videoPanel != null)
                _videoPanel.SetActive(false);
            if (_videoPlayer != null)
            {
                _videoPlayer.targetTexture = new RenderTexture(1280, 720, 0) { name = "M2_Video" };
                _videoPlayer.loopPointReached += _ => VideoFinished();
                _videoPlayer.errorReceived += (_, message) => { Debug.LogError("[Encounters] Vídeo: " + message); VideoFinished(); };
            }
            Apply(0f);
        }

        public void ShowTrainingFeedback(string whatYouDid) =>
            Show(MinReadFeedback, _feedback, _practiceTag, _retryTitle, whatYouDid, _continueButton);

        public void ShowAccident(string message) => Show(MinReadAccident, _accident, _evaluationTag, message, null, _continueButton);

        /// <summary>Un aviso con la tarjeta de la práctica (p. ej. el paso a la evaluación).</summary>
        public void ShowNotice(string tag, string title, string body, string button) =>
            Show(MinReadAccident, _feedback, tag, title, body, button);

        /// <summary>
        /// El panel de vídeo del M1. Con clip no se puede saltar (como en el M1) y se cierra solo al terminar; sin clip
        /// (aún en producción) sale el aviso de vídeo provisional y se cierra a los pocos segundos. El título va en la
        /// etiqueta de la pantalla.
        /// </summary>
        public void ShowVideo(string title, UnityEngine.Video.VideoClip clip)
        {
            _current = null;
            _videoTitle = title;
            Show(MinReadAccident, _videoPanel);
            _videoTag.text = title;
            _videoHint.text = _brakesHint;
            _videoCaption.text = clip == null ? _videoPending : string.Empty;
            _videoView.SetVideoProgress(0f);
            _videoPlaying = clip != null && _videoPlayer != null;
            _videoView.SetPlaying(_videoPlaying);
            _videoView.SetContinueEnabled(!_videoPlaying);
            if (!_videoPlaying)
            {
                _autoCloseAt = Time.unscaledTime + PendingVideoSeconds;
                return;
            }
            _readUntil = _autoCloseAt = float.PositiveInfinity; // como en el M1: el vídeo no se salta
            _videoView.ShowVideo(_videoPlayer.targetTexture);
            _videoPlayer.clip = clip;
            _videoPlayer.time = 0;
            _videoPlayer.Play();
        }

        private void VideoFinished()
        {
            if (!_videoPlaying)
                return;
            _videoPlaying = false;
            _videoView.SetPlaying(false);
            _videoView.SetContinueEnabled(true);
            _readUntil = Time.unscaledTime;
            _autoCloseAt = Time.unscaledTime + AfterVoiceSeconds;
        }

        /// <summary>
        /// Las insignias del cierre con las tarjetas de EPP del M1: cada una con su imagen, en gris lo que falta y en
        /// color lo logrado, llenándose de abajo arriba por mitades. Las imágenes finales las pone Cindy.
        /// </summary>
        public void ShowBadges(string title, IList<Badge> badges, string button)
        {
            _badges = new List<Badge>(badges);
            _current = null;
            Show(MinReadSummary, _summary);
            _summary.SetActive(true);
            var entries = new List<ComparisonEntry>();
            foreach (Badge badge in badges)
                entries.Add(new ComparisonEntry(badge.Fill >= 1f ? ItemStatus.Selected
                    : badge.Fill > 0f ? ItemStatus.ConditionDependent : ItemStatus.NotSuited, badge.Name) { Image = badge.Image });
            _summaryView.SetCards(title, null, entries);
            CardGrid grid = _summary.GetComponentInChildren<CardGrid>(true);
            for (int i = 0; grid != null && i < grid.Cards.Count && i < badges.Count; i++)
                BadgeFill.Apply(grid.Cards[i].PictureImage, badges[i].Fill, badges[i].Gray);
            _summaryButtonLabel.text = _buttonText = button;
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
            foreach (Badge badge in _badges)
                yield return (badge.Fill >= 1f ? "LLENA " : badge.Fill > 0f ? "MEDIA " : "VACIA ") + badge.Name;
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
            if (_videoPlayer != null)
                _videoPlayer.Stop();
            _videoPlaying = false;
            if (_currentRoot == _summary)
                _badges.Clear();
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
            card.ButtonLabel.text = _buttonText = button;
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
            _shownAt = Time.unscaledTime;
            _brakesArmed = false; // quien frenó al ver el peligro tiene que soltar antes: si no, se saltaría la explicación
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (Confirming && Time.unscaledTime >= _confirmUntil)
                Confirming = false;
            _shown = Mathf.MoveTowards(_shown, Visible ? 1f : 0f, dt / FadeSeconds);
            _black = Mathf.MoveTowards(_black, Blackout ? 1f : 0f, dt / FadeSeconds);
            Apply(_shown);
            if (Visible)
                ShowCountdown();
            if (_videoPlaying && _videoPlayer.length > 0)
                _videoView.SetVideoProgress((float)(_videoPlayer.time / _videoPlayer.length));
            if (!Visible || _shown < 1f)
                return;
            bool brakes = _vehicle != null && _vehicle.FrontBrake >= BrakeHeld && _vehicle.RearBrake >= BrakeHeld;
            _brakesArmed |= !brakes;
            brakes &= _brakesArmed && Time.unscaledTime >= _readUntil;
            _held = brakes ? _held + dt : 0f;
            bool enter = Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame && Time.unscaledTime >= _readUntil;
            ConfirmPressed |= enter || _held >= HoldSeconds || Time.unscaledTime >= _autoCloseAt;
        }

        /// <summary>
        /// El botón como reloj: se oscurece de izquierda a derecha y dice los segundos que faltan para que la tarjeta
        /// se cierre sola. El vídeo no lleva: tiene su barra de avance.
        /// </summary>
        private void ShowCountdown()
        {
            bool summary = _current == null && _currentRoot == _summary;
            Button button = _current != null ? _current.Button : summary ? _summaryButton : null;
            TMP_Text label = _current != null ? _current.ButtonLabel : summary ? _summaryButtonLabel : null;
            if (button == null || label == null || float.IsInfinity(_autoCloseAt))
                return;
            float left = Mathf.Max(0f, _autoCloseAt - Time.unscaledTime);
            float elapsed = 1f - left / Mathf.Max(0.01f, _autoCloseAt - _shownAt);
            Countdown(button).anchorMax = new Vector2(elapsed, 1f);
            label.text = _buttonText + " · " + Mathf.CeilToInt(left);
        }

        private static RectTransform Countdown(Button button)
        {
            var existing = (RectTransform)button.transform.Find("Countdown");
            if (existing != null)
                return existing;
            var pill = button.GetComponent<Image>();
            var fill = new GameObject("Countdown", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            fill.transform.SetParent(button.transform, false);
            fill.transform.SetAsFirstSibling(); // detrás del texto
            fill.sprite = pill != null ? pill.sprite : null;
            fill.type = pill != null ? pill.type : Image.Type.Simple;
            fill.pixelsPerUnitMultiplier = pill != null ? pill.pixelsPerUnitMultiplier : 1f;
            fill.color = new Color(0f, 0f, 0f, 0.25f);
            fill.raycastTarget = false;
            RectTransform rect = fill.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = new Vector2(0f, 1f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        private void Apply(float amount)
        {
            _veil.enabled = amount > 0f || _black > 0f;
            _veil.GetPropertyBlock(_properties);
            // El fundido de los saltos gana al gris: es negro y opaco.
            _properties.SetColor(ColorId, _black > 0f ? new Color(0f, 0f, 0f, _black) : new Color(0.45f, 0.45f, 0.45f, GrayAlpha * amount));
            _veil.SetPropertyBlock(_properties);
            if (_currentRoot != null)
                _currentRoot.SetActive(Visible); // la tarjeta está desde el primer instante; el velo funde detrás
            _confirmation.SetActive(Confirming && !Visible);
        }
    }
}
