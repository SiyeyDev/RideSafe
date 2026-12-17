using System;
using System.Collections.Generic;
using Cachacos;
using TMPro;
using UnityEngine;

namespace RideSafe.Module01
{
    /// <summary>
    /// Presenta un elemento al frente del aprendiz girando despacio, con su nombre
    /// arriba y la confirmación abajo.
    /// <para>
    /// No decide nada sobre corrección: responder que sí solo registra la elección.
    /// Responder que no devuelve el objeto a su sitio sin dejar rastro, y la zona
    /// sigue abierta.
    /// </para>
    /// </summary>
    [AddComponentMenu("RideSafe/Module 01/Item Inspector")]
    public class ItemInspector : MonoBehaviour
    {
        /// <summary>
        /// Lado mayor al que se normaliza todo objeto presentado. El montador de escena lo usa
        /// para colocar el nombre y el popup fuera de la silueta del modelo, así que vive aquí
        /// y no como número suelto en los dos sitios.
        /// </summary>
        public const float DisplaySize = .32f;

        /// <summary>El lado mayor en el pedestal: el de su presentación, si la tiene; si no, <see cref="DisplaySize"/>.</summary>
        public static float SizeFor(SafetyItemSO item) =>
            item != null && item.Presentation.DisplaySize > 0f ? item.Presentation.DisplaySize : DisplaySize;

        [Tooltip("Dónde se instancia el objeto presentado.")]
        [SerializeField] private Transform _stage;

        [Tooltip("La cara de arriba del podio: lo presentado se apoya en ella. Vacío = se centra en el stage.")]
        [SerializeField] private Transform _surface;

        [Tooltip("Grados por segundo del giro de presentación.")]
        [SerializeField] private float _rotationSpeed = 25f;

        [Tooltip("Texto del nombre, arriba del objeto.")]
        [SerializeField] private TMP_Text _nameLabel;

        [Tooltip("Raíz del popup de confirmación, abajo del objeto.")]
        [SerializeField] private GameObject _confirmRoot;

        [Tooltip("Texto de la pregunta de confirmación.")]
        [SerializeField] private TMP_Text _questionLabel;

        [SerializeField] private UnityEngine.UI.Button _acceptButton;
        [SerializeField] private UnityEngine.UI.Button _declineButton;

        [Tooltip("Clave de la pregunta. Nunca texto literal.")]
        [SerializeField] private string _questionKey = "M1/Confirm_Question";

        private GameObject _instance;
        [SerializeField] private GameObject _pedestal;

        [Tooltip("Por donde suena la locución del elemento. Opcional.")]
        [SerializeField] private AudioSource _voice;
        private string _activeQuestion;
        public void SetQuestion(string key) => _activeQuestion = key;

        /// <summary>
        /// ✓ con el peso de una acción primaria, o neutral e igual a ✕. En los EPP la respuesta se
        /// evalúa y ninguna opción puede parecer la correcta (gramática G2 del plan de la revisión
        /// del 24-11); en el vehículo, ✓ confirma la revisión y es la primaria. Lo decide la sección,
        /// como la pregunta.
        /// </summary>
        public void SetAcceptEmphasis(bool primary)
        {
            if (_acceptButton != null && _acceptButton.TryGetComponent(out RideSafe.UI.SelectableStyle style))
                style.SetEmphasis(primary);
        }

        /// <summary>
        /// Pregunta de ESTA presentación, cuando es distinta de la de la zona. Un EPP ya
        /// elegido pregunta si quitarlo.
        /// <para>
        /// Va por presentación y no por <see cref="SetQuestion"/> porque esa es la de la zona
        /// entera y se queda puesta: pisarla dejaría «¿quitarlo?» en el siguiente elemento, que
        /// no está elegido.
        /// </para>
        /// </summary>
        private string _presentQuestion;

        /// <summary>
        /// La clave que se va a pintar, por orden: la de esta presentación, la de la zona, la
        /// del prefab. Expuesta para que un test afirme sin leer la pantalla.
        /// <para>
        /// Con <c>IsNullOrEmpty</c> y no <c>??</c>: la cadena vacía no la atrapa <c>??</c>, y un
        /// <c>SetQuestion("")</c> dejaba la pregunta muda. Ya pasó.
        /// </para>
        /// </summary>
        public string QuestionKey
        {
            get
            {
                if (!string.IsNullOrEmpty(_presentQuestion))
                    return _presentQuestion;
                return string.IsNullOrEmpty(_activeQuestion) ? _questionKey : _activeQuestion;
            }
        }
        private ILocalizationProvider _localization;

        public event Action<SafetyItemSO> Accepted;
        public event Action<SafetyItemSO> Declined;

        /// <summary>
        /// Un elemento acaba de salir al pedestal. Lo escucha quien tenga que esconder su
        /// gemelo de la mesa: lo que gira aquí es una copia, así que sin eso se ven dos.
        /// </summary>
        public event Action<SafetyItemSO> Presenting;

        /// <summary>Se cerró la presentación, por aceptar, por rechazar o por presentar otro.</summary>
        public event Action Dismissed;

        public SafetyItemSO Current { get; private set; }
        public bool IsPresenting => Current != null;

        private void Awake()
        {
            _localization = ServiceLocator.Instance.RequestService<ILocalizationProvider>();
            if (_localization != null) _localization.LanguageChanged += RefreshText;

            if (_acceptButton != null)
                _acceptButton.onClick.AddListener(Accept);
            if (_declineButton != null)
                _declineButton.onClick.AddListener(Decline);

            SetChromeVisible(false);
        }

        private void OnDestroy()
        {
            if (_localization != null) _localization.LanguageChanged -= RefreshText;
            if (_acceptButton != null)
                _acceptButton.onClick.RemoveListener(Accept);
            if (_declineButton != null)
                _declineButton.onClick.RemoveListener(Decline);
        }

        /// <summary>
        /// ¿Lo que hay en el pedestal es un objeto, o el signo de los puntos sin pieza? El signo
        /// <b>no gira</b>: es texto plano y al dar media vuelta se quedaría de canto y luego del
        /// revés. Lo que gira es lo que tiene volumen.
        /// </summary>
        private bool _spins;

        /// <summary>Lo que se ve en el pedestal, para que un test afirme sin mirar la pantalla.</summary>
        public bool PresentsSolid => _spins;

        /// <summary>El punto del podio, para orientar lo presentado.</summary>
        public Transform Stage => _stage;

        /// <summary>Sin la vuelta de presentación: la dirección se mueve sola y girando no se entendía.</summary>
        public void HoldStill() => _spins = false;

        /// <summary>
        /// Lo que hay montado sobre el pedestal ahora mismo, o null. Expuesto para que un test
        /// afirme lo que se va a dibujar en vez de mirar una captura.
        /// </summary>
        public Transform Presented => _instance == null ? null : _instance.transform;

        private void Update()
        {
            if (_spins)
                Spin(Time.deltaTime);
        }

        /// <summary>
        /// Una vuelta de presentación, sobre el eje del podio y no el del mundo: la presentación
        /// cuelga de la cámara, y al mirar hacia abajo el objeto atravesaría el disco.
        /// </summary>
        public void Spin(float seconds)
        {
            if (_instance != null && _stage != null)
                _instance.transform.Rotate(_stage.up, _rotationSpeed * seconds, Space.World);
        }

        public void Present(SafetyItemSO item) => Present(item, null, null);

        public void Present(SafetyItemSO item, Transform source) => Present(item, source, null);

        /// <summary>
        /// Presenta el elemento en el pedestal. <paramref name="source"/> es el objeto de la
        /// escena del que copiar: el EPP de la mesa, o la pieza del vehículo cuando la hay.
        /// <para>
        /// <b>Nunca una esfera blanca.</b> Los cinco puntos del vehículo no tienen modelo propio
        /// —no existe «el freno» como asset—, y antes se les fabricaba una primitiva: al pulsar
        /// «llantas» lo que giraba era una bola. Desde el garaje v8 el manubrio y la rueda
        /// trasera existen de verdad, así que se enseña <b>una copia de la pieza</b>; y donde no
        /// hay pieza se enseña el <c>!</c>, que es el mismo idioma que el marcador del mundo.
        /// </para>
        /// </summary>
        public GameObject Present(SafetyItemSO item, Transform source, string questionKey) =>
            PresentWith(item, questionKey, () => CopyOf(source));

        /// <summary>
        /// Presenta un punto del vehículo con <b>exactamente</b> las piezas que se delinean, cada una
        /// sin lo que cuelga de ella (Cindy, 2026-10-21). En la e-bike nueva el tenedor de la
        /// dirección es el padre de la rueda, la luz, los frenos y la pantalla: copiarlo con sus
        /// hijos ponía en el pedestal todo el tren delantero para «Dirección y manubrio».
        /// </summary>
        public GameObject PresentParts(SafetyItemSO item, IReadOnlyList<Transform> parts, string questionKey, float size = 0f) =>
            PresentWith(item, questionKey, () => CopyOfParts(parts), size);

        /// <summary>
        /// Presenta un modelo propio del podio en vez de copiar piezas del vehículo: los frenos de la
        /// bici enseñan el manubrio entero (<c>frenos.fbx</c>). Devuelve lo que quedó sobre el
        /// pedestal, para delinear en él, o null si no hay pedestal.
        /// </summary>
        public GameObject PresentModel(SafetyItemSO item, GameObject prefab, string questionKey, float size = 0f) =>
            PresentWith(item, questionKey, () =>
            {
                if (prefab == null) return null;
                GameObject copy = Instantiate(prefab, _instance.transform);
                copy.name = prefab.name; // sin «(Clone)»: OutlinePodium y la animación buscan por nombre de pieza
                return copy;
            }, size);

        /// <param name="size">Lado mayor en el podio para este vehículo; 0 = el del elemento (<see cref="SizeFor"/>).</param>
        private GameObject PresentWith(SafetyItemSO item, string questionKey, Func<GameObject> copy, float size = 0f)
        {
            GameObject model = null;
            if (item == null)
                return null;
            Dismiss();
            Current = item;
            _presentQuestion = questionKey;
            // Antes de instanciar la copia: así el de la mesa ya está escondido cuando el del
            // pedestal aparece, y no hay un fotograma con los dos a la vista.
            Presenting?.Invoke(item);
            if (_stage != null)
            {
                _instance = new GameObject("PresentedItem");
                _instance.transform.SetParent(_stage, false);
                model = BuildDisplay(item, copy);
                model.transform.SetParent(_instance.transform, false);
                _spins = model.GetComponentsInChildren<Renderer>().Length > 0;
                foreach (Collider collider in model.GetComponentsInChildren<Collider>()) collider.enabled = false;
                var renderers = model.GetComponentsInChildren<Renderer>();
                if (renderers.Length > 0)
                {
                    Bounds bounds = BoundsOf(renderers);
                    float longest = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
                    if (longest > 0) model.transform.localScale *= (size > 0f ? size : SizeFor(item)) / longest;
                    // T11: el giro inicial antes de centrar y apoyar, que cambia la caja; el giro
                    // automático sigue desde ahí. La distancia extra aleja todo el conjunto.
                    ItemPresentation presentation = item.Presentation;
                    if (presentation.InitialYaw != 0f)
                        model.transform.Rotate(_stage.up, presentation.InitialYaw, Space.World);
                    if (presentation.ExtraDistance != 0f)
                        _instance.transform.localPosition += Vector3.forward * presentation.ExtraDistance;
                    bounds = BoundsOf(renderers);
                    model.transform.position += _instance.transform.position - bounds.center;
                    if (_surface != null)
                        RestOnSurface(model.transform, BoundsOf(renderers));
                }
            }
            RefreshText();
            SetChromeVisible(true);
            Speak(item);
            return model;
        }

        private static Bounds BoundsOf(Renderer[] renderers)
        {
            Bounds bounds = renderers[0].bounds;
            foreach (Renderer renderer in renderers)
                bounds.Encapsulate(renderer.bounds);
            return bounds;
        }

        /// <summary>
        /// Baja lo presentado hasta que su punto más bajo toque el podio (PO, 2026-11-06: «que todos
        /// los EPP se pongan sobre este»). Centrado en el stage solo lo más alto llegaba al disco; un
        /// teléfono o unos guantes, de 32 cm de largo y 3 de alto, flotaban a media altura. Se mide
        /// a lo largo del eje del podio, que cuelga de la cámara y se inclina con la cabeza.
        /// </summary>
        private void RestOnSurface(Transform model, Bounds bounds)
        {
            Vector3 up = _stage.up;
            float lowest = float.MaxValue;
            for (int i = 0; i < 8; i++)
            {
                Vector3 corner = bounds.center + Vector3.Scale(bounds.extents,
                    new Vector3((i & 1) == 0 ? -1f : 1f, (i & 2) == 0 ? -1f : 1f, (i & 4) == 0 ? -1f : 1f));
                lowest = Mathf.Min(lowest, Vector3.Dot(corner, up));
            }
            model.position += up * (Vector3.Dot(_surface.position, up) - lowest);
        }

        /// <summary>
        /// Qué se pone sobre el pedestal, por orden: una copia del objeto que está en la
        /// escena, su modelo del catálogo, o el signo de exclamación. Lo que no se pone nunca
        /// es una esfera.
        /// <para>
        /// <b>Primero la copia del objeto de la escena, y no el prefab del catálogo.</b> Medido
        /// el 2026-10-16: instanciar el FBX da una pose distinta a la que el arte dejó en la
        /// mesa en <b>12 de los 13</b> EPP —el casco bueno y las gafas a 270° en Y, el jean
        /// ajustado a 270° en X y con escala 0.1, el teléfono a (270, 270, 0)—, así que un
        /// pantalón doblado que en la mesa se ve plano salía de canto en el pedestal. Y en los
        /// pares que entrega el arte (coderas, rodilleras) el FBX es <i>una</i> pieza y la mesa
        /// tiene <i>dos</i>, así que el pedestal enseñaba media codera. El cliente lo vio como
        /// «el del pedestal no es el de la mesa», y tenía razón.
        /// </para>
        /// <para>
        /// El prefab del catálogo se queda como respaldo: sirve al greybox y a cualquier
        /// elemento que algún día no tenga objeto en la escena.
        /// </para>
        /// </summary>
        private GameObject BuildDisplay(SafetyItemSO item, Func<GameObject> copyOfScene)
        {
            // Antes que nada, el modelo de inspección si lo hay: es el caso del pantalón, que en
            // la mesa va doblado y en el pedestal se abre (PO, 2026-10-29). Es la única forma de
            // que el aprendiz lea si es ceñido o ancho, que es justo lo que se evalúa, sin tener
            // la prenda de pie ocupando el suelo del garaje.
            if (item != null && item.InspectPrefab != null)
                return Instantiate(item.InspectPrefab, _instance.transform);

            GameObject copy = copyOfScene();
            if (copy != null)
                return copy;

            if (item.DisplayPrefab != null)
                return Instantiate(item.DisplayPrefab, _instance.transform);

            return BuildGlyph();
        }

        /// <summary>
        /// Una COPIA de las mallas visibles de <paramref name="source"/>, conservando la pose
        /// que tienen en el mundo. Devuelve null si no hay nada que copiar.
        /// <para>
        /// Copia y no el original: mover la pieza la haría desaparecer de la bici —o el EPP de
        /// la mesa— justo mientras el aprendiz la inspecciona.
        /// </para>
        /// <para>
        /// Solo lo <b>visible</b>: las esferas de clic de los cinco puntos del vehículo llevan
        /// el renderer apagado, y de ahí no se puede copiar nada. Esos caen al signo, que es lo
        /// correcto y lo que ya hacían.
        /// </para>
        /// </summary>
        private GameObject CopyOf(Transform source) =>
            source == null ? null : VisibleMeshCopy.Of(source.GetComponentsInChildren<MeshRenderer>(true), source.name, _instance.transform, source);

        /// <summary>La malla propia de cada pieza, sin sus hijos: ver <see cref="PresentParts"/>.</summary>
        private GameObject CopyOfParts(IReadOnlyList<Transform> parts)
        {
            if (parts == null || parts.Count == 0)
                return null;
            List<MeshRenderer> own = new List<MeshRenderer>();
            foreach (Transform part in parts)
            {
                MeshRenderer renderer = part != null ? part.GetComponent<MeshRenderer>() : null;
                if (renderer != null)
                    own.Add(renderer);
            }
            GameObject root = Copy(own, parts[0] != null ? parts[0].name : "Parts");
            if (root != null && root.transform.childCount > 1)
                SideBySide(root.transform);
            return root;
        }

        /// <summary>
        /// Las piezas de un mismo punto, una al lado de la otra y no a la distancia que tienen en
        /// el vehículo. Captura 2026-10-21: las dos luces de la e-bike están a 1 m y miden 9 cm, y
        /// al escalar el conjunto al pedestal cada una quedaba en nada; el pedestal se veía vacío.
        /// Cada pieza conserva su pose; solo se mueve.
        /// </summary>
        private static void SideBySide(Transform root)
        {
            float largest = 0f;
            foreach (Transform piece in root)
                largest = Mathf.Max(largest, piece.GetComponent<Renderer>().bounds.size.magnitude);
            float gap = largest * .15f, cursor = 0f;
            var placed = new List<(Bounds Before, Vector3 Shift)>();
            foreach (Transform piece in root)
            {
                Bounds bounds = piece.GetComponent<Renderer>().bounds;
                // Una pieza dentro de otra —el rin en su neumático, reunión 09-12— viaja con ella:
                // separadas, en el podio parecían otra rueda.
                int host = placed.FindIndex(p => p.Before.Contains(bounds.center));
                Vector3 shift;
                if (host >= 0)
                    shift = placed[host].Shift;
                else
                {
                    shift = new Vector3(cursor + bounds.extents.x, 0f, 0f) - bounds.center;
                    cursor += bounds.size.x + gap;
                }
                piece.position += shift;
                placed.Add((bounds, shift));
            }
        }

        private GameObject Copy(IEnumerable<MeshRenderer> renderers, string rootName) =>
            VisibleMeshCopy.Of(renderers, rootName, _instance.transform);

        /// <summary>
        /// El mismo aro pendiente que marca el punto en el mundo (plan de la revisión del 24-11, T4:
        /// antes era la «!»), para los que no tienen ni modelo ni pieza: el freno vive dentro del
        /// manubrio, la batería dentro del marco y el faro no existe como objeto.
        /// </summary>
        private GameObject BuildGlyph()
        {
            const float side = MarkerTextures.Size;
            GameObject go = new GameObject("Glyph", typeof(RectTransform), typeof(Canvas));
            go.transform.SetParent(_instance.transform, false);
            ((RectTransform)go.transform).sizeDelta = new Vector2(side, side);
            go.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            // El escalado generico de Present mide Renderers, y un canvas no tiene: si no se
            // escala aqui, el signo mide 128 METROS. Ya paso con el marcador del mundo.
            go.transform.localScale = Vector3.one * (DisplaySize / side);

            GameObject ring = new GameObject("Ring", typeof(RectTransform));
            ring.transform.SetParent(go.transform, false);
            RectTransform rect = (RectTransform)ring.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;

            UnityEngine.UI.RawImage image = ring.AddComponent<UnityEngine.UI.RawImage>();
            MarkerStyle pending = MarkerStyles.For(MarkerState.Pending);
            image.texture = MarkerTextures.For(pending);
            image.color = MarkerStyles.Tint(pending.Ring);
            image.raycastTarget = false;
            return go;
        }

        /// <summary>Solo para tests y para el montador de escena.</summary>
        public void ConfigureSurfaceForTests(Transform surface) => _surface = surface;

        public void ConfigureForTests(Transform stage) => _stage = stage;

        /// <summary>
        /// Suelta la locución del elemento, si existe.
        /// <para>
        /// Hoy no hay ningún clip en el proyecto, así que esto no suena nunca y <b>no avisa de
        /// nada</b>: un aviso por cada objeto en cada recorrido sería ruido, no información.
        /// La falta de locuciones está donde tiene que estar, en el documento de pendientes.
        /// </para>
        /// </summary>
        [Tooltip("Carpeta de Resources donde viven las locuciones, por idioma.")]
        [SerializeField] private string _voiceFolder = "Sounds/M1";

        /// <summary>
        /// Lo que se oye al sacar el elemento al pedestal: <b>su nombre</b>, en el idioma
        /// elegido.
        /// <para>
        /// El nombre y no el «por qué». Decir «es la única protección de la cabeza» mientras el
        /// aprendiz decide si se lo lleva es darle la respuesta: sesga la elección y el
        /// ejercicio deja de medir nada. El motivo de cada cosa se explica <b>al final</b>, con
        /// el video. Lo pidió Charlie el 2026-10-16, después de oírlo al revés.
        /// </para>
        /// <para>
        /// Se resuelve por idioma y no desde <see cref="SafetyItemSO.PromptClip"/> porque ese
        /// campo es <b>un solo clip</b>: con él, quien juegue en inglés oiría español. La
        /// locución vive en <c>Resources/Sounds/M1/&lt;idioma&gt;/&lt;clave&gt;</c>, que es justo donde
        /// la escribe la herramienta que las genera, así que no hay que arrastrar ni un asset.
        /// </para>
        /// <para>
        /// <see cref="SafetyItemSO.PromptClip"/> sigue mandando si alguien cablea uno a mano:
        /// sirve para una locución suelta que no venga de la herramienta.
        /// </para>
        /// <para>
        /// Sin clip no pasa nada y no se avisa: que falte una locución es el estado normal
        /// mientras se graban.
        /// </para>
        /// </summary>
        private void Speak(SafetyItemSO item)
        {
            if (_voice == null)
                return;

            AudioClip clip = item.PromptClip;
            if (clip == null && _localization != null)
                clip = Cachacos.LocalizedResource.Load<AudioClip>(
                    _voiceFolder, _localization.CurrentLanguage, item.NameKey);
            if (clip == null)
                return;

            _voice.Stop();
            _voice.clip = clip;
            _voice.Play();
        }

        private void RefreshText()
        {
            if (Current == null) return;
            if (_nameLabel != null) _nameLabel.text = Translate(Current.NameKey);
            // ?? no atrapa la cadena vacia, y un SetQuestion("") dejaba la pregunta en blanco.
            if (_questionLabel != null)
                _questionLabel.text = Translate(QuestionKey);
        }

        public void Accept()
        {
            if (!IsPresenting)
                return;
            SafetyItemSO item = Current;
            Dismiss();
            Accepted?.Invoke(item);
        }

        public void Decline()
        {
            if (!IsPresenting)
                return;
            SafetyItemSO item = Current;
            Dismiss();
            Declined?.Invoke(item);
        }

        private void Dismiss()
        {
            bool was = Current != null;
            Current = null;
            _presentQuestion = null;
            if (was)
                Dismissed?.Invoke();
            if (_instance != null)
            {
                // DestroyImmediate en editor fuera de Play; Destroy en runtime.
                if (Application.isPlaying)
                    Destroy(_instance);
                else
                    DestroyImmediate(_instance);
                _instance = null;
            }
            SetChromeVisible(false);
        }

        /// <summary>
        /// Mismo contrato que <see cref="UI.UIText.Resolve"/>: si el término no existe o está
        /// vacío, se cae a la clave.
        /// <para>
        /// Sin esta caída, un término borrado del I2 no se ve como "falta traducir" sino como
        /// un popup SIN pregunta, que es mucho más difícil de notar y de atribuir.
        /// </para>
        /// </summary>
        private string Translate(string key)
        {
            if (string.IsNullOrEmpty(key))
                return key;
            string text = _localization != null ? _localization.GetTranslation(key) : null;
            return string.IsNullOrEmpty(text) ? key : text;
        }

        private void SetChromeVisible(bool visible)
        {
            if (_pedestal != null) _pedestal.SetActive(visible);
            if (_confirmRoot != null)
                _confirmRoot.SetActive(visible);
            if (_nameLabel != null)
                _nameLabel.gameObject.SetActive(visible);
        }
    }
}
