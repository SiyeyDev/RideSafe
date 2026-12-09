using UnityEngine;

namespace RideSafe.Module02.AutoHand
{
    /// <summary>
    /// Oscurece los bordes de la vista al girar o cambiar de velocidad, según el modo. Es un anillo delante de la
    /// cámara: las manos y el manubrio quedan por delante y siguen dando una referencia fija.
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class RideVignette : MonoBehaviour
    {
        private const int Segments = 48;
        private const float FadeSeconds = 0.3f;
        private const float Invisible = 0.01f;
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        [SerializeField] private RideRigSpike _spike;
        [Tooltip("Medio ángulo de la zona que siempre queda clara.")]
        [SerializeField, Range(5f, 60f)] private float _clearAngle = 22f;
        [Tooltip("Medio ángulo a partir del que el borde es totalmente oscuro.")]
        [SerializeField, Range(10f, 70f)] private float _darkAngle = 42f;

        private MeshRenderer _renderer;
        private MaterialPropertyBlock _properties;
        private Mesh _ring;

        public float Strength { get; private set; }

        private void Awake()
        {
            _renderer = GetComponent<MeshRenderer>();
            _properties = new MaterialPropertyBlock();
            _ring = BuildRing(Tangent(_clearAngle), Tangent(_darkAngle), Tangent(80f));
            GetComponent<MeshFilter>().sharedMesh = _ring;
            _renderer.enabled = false;
        }

        private void OnDestroy() => Destroy(_ring);

        private void LateUpdate()
        {
            float target = _spike.MotionIntensity * _spike.Mode.Vignette;
            Strength = Mathf.MoveTowards(Strength, target, Time.deltaTime / FadeSeconds);
            _renderer.enabled = Strength > Invisible;
            _properties.SetColor(ColorId, new Color(0f, 0f, 0f, Strength));
            _renderer.SetPropertyBlock(_properties);
        }

        private static float Tangent(float degrees) => Mathf.Tan(degrees * Mathf.Deg2Rad);

        /// <summary>Tres círculos a 1 m: transparente en el interior y opaco desde el segundo hacia afuera.</summary>
        private static Mesh BuildRing(params float[] radii)
        {
            var vertices = new Vector3[Segments * radii.Length];
            var colors = new Color[vertices.Length];
            var triangles = new int[Segments * (radii.Length - 1) * 6];
            int t = 0;
            for (int i = 0; i < vertices.Length; i++)
            {
                int ring = i / Segments, next = ring * Segments + (i + 1) % Segments;
                float angle = i % Segments * 2f * Mathf.PI / Segments;
                vertices[i] = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * radii[ring];
                colors[i] = new Color(1f, 1f, 1f, ring == 0 ? 0f : 1f);
                if (ring == radii.Length - 1)
                    continue;
                triangles[t++] = i;
                triangles[t++] = i + Segments;
                triangles[t++] = next;
                triangles[t++] = next;
                triangles[t++] = i + Segments;
                triangles[t++] = next + Segments;
            }
            return new Mesh { name = "RideVignette", vertices = vertices, colors = colors, triangles = triangles };
        }
    }
}
