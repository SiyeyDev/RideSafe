using System;
using System.Collections.Generic;
using Autohand;
using UnityEngine;
using UnityEngine.Events;

namespace RideSafe.UI
{
    /// <summary>
    /// Root of a module's UI prefab. Owns the module's panels and shows one at a time.
    /// <para>
    /// Also keeps the world-space canvas clickable by AutoHand's XRPlayer: HandCanvasPointer
    /// hands its UI camera only to canvases that exist when it starts, so a module prefab
    /// loaded later (additive scene, runtime spawn) would ignore the ray without this.
    /// Panels need no EventSystem of their own; AutoHand's AutoInputModule provides it.
    /// </para>
    /// </summary>
    [RequireComponent(typeof(Canvas))]
    [DisallowMultipleComponent]
    public class ModuleUI : MonoBehaviour
    {
        [Serializable]
        public struct Panel
        {
            public string Id;
            public GameObject Root;
        }

        [SerializeField] private List<Panel> _panels = new List<Panel>();
        [Tooltip("Panel shown on enable. Empty keeps the current state.")]
        [SerializeField] private string _startPanel;
        [Tooltip("Fade + scale panels in and fade them out (motion grammar G7). Off = instant, as before.")]
        [SerializeField] private bool _animateTransitions;

        public UnityEvent<string> onPanelShown = new UnityEvent<string>();

        public string Current { get; private set; }

        /// <summary>Whether panels animate in and out. The approved layouts do not change; only the motion.</summary>
        public bool AnimateTransitions
        {
            get => _animateTransitions;
            set => _animateTransitions = value;
        }

        /// <summary>
        /// Every module switches instantly while set: for walk-through tests that measure a panel in
        /// the same frame it opens or closes. The motion itself has its own tests.
        /// </summary>
        public static bool InstantTransitions { get; set; }

        private readonly Dictionary<GameObject, Coroutine> _tweens = new Dictionary<GameObject, Coroutine>();

        /// <summary>True while any panel is fading in or out; false once every panel is settled.</summary>
        public bool IsTransitioning => _tweens.Count > 0;

        /// <summary>Panels fading out: they finish leaving even if the module is disabled.</summary>
        private readonly HashSet<GameObject> _leaving = new HashSet<GameObject>();

        private bool Animates => _animateTransitions && !InstantTransitions && Application.isPlaying && isActiveAndEnabled;

        private void OnEnable()
        {
            BindToHandPointer();
            if (!string.IsNullOrEmpty(_startPanel))
                Show(_startPanel);
        }

        /// <summary>
        /// Shows one panel by id and hides the rest. Animated, the panel on screen fades out first and
        /// only then the next one fades in (PO, 2026-12-04: «cuando termine el fadeout inicia el fadein»),
        /// so two panels are never seen moving at once (G8). The flow never waits: <see cref="Current"/>
        /// changes now, and the incoming panel is already active (only invisible and not clickable).
        /// </summary>
        public void Show(string panelId)
        {
            int target = _panels.FindIndex(p => p.Id == panelId);
            if (target < 0)
            {
                Debug.LogError("[RideSafe.UI] Module '" + name + "' has no panel '" + panelId + "'.", this);
                return;
            }

            bool anyLeaving = false;
            for (int i = 0; i < _panels.Count; i++)
            {
                GameObject root = _panels[i].Root;
                if (i == target || root == null || !root.activeSelf)
                    continue;
                anyLeaving |= Leave(root);
            }

            GameObject shown = _panels[target].Root;
            if (shown != null)
                Arrive(shown, anyLeaving);
            Current = panelId;
            onPanelShown.Invoke(panelId);
        }

        /// <summary>Takes a panel off screen; true if it is fading out (so the next one waits).</summary>
        private bool Leave(GameObject root)
        {
            if (!Animates)
            {
                StopTween(root);
                root.SetActive(false);
                return false;
            }
            if (_leaving.Contains(root))
                return true;               // already on its way out: let it finish
            CancelTween(root);
            _tweens[root] = StartCoroutine(Exit(root));
            return true;
        }

        private void Arrive(GameObject root, bool afterExit)
        {
            bool wasShown = root.activeSelf && !_leaving.Contains(root);
            bool settled = wasShown && !_tweens.ContainsKey(root);
            CancelTween(root);
            if (!Animates || settled)
            {
                root.SetActive(true);
                Settle(root);
                return;
            }
            CanvasGroup group = Group(root);
            if (!root.activeSelf)
                group.alpha = 0f;
            root.SetActive(true);
            _tweens[root] = StartCoroutine(Enter(root, afterExit ? UITokens.Motion.PanelExit : 0f));
        }

        public void HideAll()
        {
            for (int i = 0; i < _panels.Count; i++)
            {
                GameObject root = _panels[i].Root;
                if (root == null)
                    continue;
                if (root.activeSelf)
                    Leave(root);
                else
                    StopTween(root);
            }
            // The logic never waits for the motion: the panel is gone for the flow right now.
            Current = null;
        }

        #region Motion (G7: fade + scale .96 → 1 in, fade out, no bounce)

        private static CanvasGroup Group(GameObject root) =>
            root.TryGetComponent(out CanvasGroup group) ? group : root.AddComponent<CanvasGroup>();

        private static void Settle(GameObject root)
        {
            if (root.TryGetComponent(out CanvasGroup group))
            {
                group.alpha = 1f;
                group.blocksRaycasts = true;
            }
            root.transform.localScale = Vector3.one;
        }

        /// <summary>Disabled mid-motion: a panel on its way out finishes leaving, one coming in finishes arriving.</summary>
        private void OnDisable()
        {
            foreach (GameObject root in new List<GameObject>(_tweens.Keys))
            {
                if (root == null)
                    continue;
                if (_leaving.Contains(root))
                    root.SetActive(false);
                Settle(root);
            }
            _tweens.Clear();
            _leaving.Clear();
        }

        /// <summary>Stops a panel's motion and leaves it fully shown (or hidden, by its caller).</summary>
        private void StopTween(GameObject root)
        {
            if (!_tweens.ContainsKey(root) && !_leaving.Contains(root))
                return;
            CancelTween(root);
            Settle(root);
        }

        /// <summary>Stops a panel's motion where it is: the next one picks up from its current alpha.</summary>
        private void CancelTween(GameObject root)
        {
            if (_tweens.TryGetValue(root, out Coroutine running) && running != null)
                StopCoroutine(running);
            _tweens.Remove(root);
            _leaving.Remove(root);
        }

        private System.Collections.IEnumerator Enter(GameObject root, float delay)
        {
            CanvasGroup group = Group(root);
            // Invisible and not clickable while the previous panel leaves.
            group.blocksRaycasts = false;
            for (float t = 0f; t < delay; t += Time.unscaledDeltaTime)
                yield return null;
            group.blocksRaycasts = true;
            float from = group.alpha;
            for (float t = 0f; t < UITokens.Motion.PanelEnter; t += Time.unscaledDeltaTime)
            {
                float k = UITokens.Motion.EaseOut(t / UITokens.Motion.PanelEnter);
                group.alpha = Mathf.Lerp(from, 1f, k);
                root.transform.localScale = Vector3.one * Mathf.Lerp(UITokens.Motion.PanelEnterScale, 1f, k);
                yield return null;
            }
            Settle(root);
            _tweens.Remove(root);
        }

        private System.Collections.IEnumerator Exit(GameObject root)
        {
            CanvasGroup group = Group(root);
            _leaving.Add(root);
            // A panel on its way out is not clickable: no double press while it fades.
            group.blocksRaycasts = false;
            float from = group.alpha;
            for (float t = 0f; t < UITokens.Motion.PanelExit; t += Time.unscaledDeltaTime)
            {
                group.alpha = from * (1f - UITokens.Motion.EaseOut(t / UITokens.Motion.PanelExit));
                yield return null;
            }
            _leaving.Remove(root);
            root.SetActive(false);
            Settle(root);
            _tweens.Remove(root);
        }

        #endregion

        /// <summary>Returns a panel's component, e.g. Get&lt;ChecklistView&gt;("Preparation").</summary>
        public T Get<T>(string panelId) where T : Component
        {
            for (int i = 0; i < _panels.Count; i++)
            {
                if (_panels[i].Id == panelId && _panels[i].Root != null)
                    return _panels[i].Root.GetComponent<T>();
            }
            return null;
        }

        private void BindToHandPointer()
        {
            Canvas canvas = GetComponent<Canvas>();
            if (canvas.renderMode != RenderMode.WorldSpace || canvas.worldCamera != null)
                return;
            if (FindAnyObjectByType<HandCanvasPointer>(FindObjectsInactive.Include) == null)
                return;
            canvas.worldCamera = HandCanvasPointer.UICamera;
        }
    }
}
