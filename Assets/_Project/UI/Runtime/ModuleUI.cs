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

        private bool Animates => _animateTransitions && !InstantTransitions && Application.isPlaying && isActiveAndEnabled;

        private void OnEnable()
        {
            BindToHandPointer();
            if (!string.IsNullOrEmpty(_startPanel))
                Show(_startPanel);
        }

        /// <summary>Shows one panel by id and hides the rest.</summary>
        public void Show(string panelId)
        {
            bool found = false;
            for (int i = 0; i < _panels.Count; i++)
            {
                bool match = _panels[i].Id == panelId;
                found |= match;
                GameObject root = _panels[i].Root;
                if (root == null)
                    continue;
                // The panel being left goes at once: two panels never animate together (G8).
                StopTween(root);
                bool wasShown = root.activeSelf;
                root.SetActive(match);
                if (match && Animates && !wasShown)
                    _tweens[root] = StartCoroutine(Enter(root));
                else if (match)
                    Settle(root);
            }

            if (!found)
            {
                Debug.LogError("[RideSafe.UI] Module '" + name + "' has no panel '" + panelId + "'.", this);
                return;
            }
            Current = panelId;
            onPanelShown.Invoke(panelId);
        }

        public void HideAll()
        {
            for (int i = 0; i < _panels.Count; i++)
            {
                GameObject root = _panels[i].Root;
                if (root == null)
                    continue;
                StopTween(root);
                if (Animates && root.activeSelf)
                    _tweens[root] = StartCoroutine(Exit(root));
                else
                    root.SetActive(false);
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
                bool leaving = root.TryGetComponent(out CanvasGroup group) && !group.blocksRaycasts;
                if (leaving)
                    root.SetActive(false);
                Settle(root);
            }
            _tweens.Clear();
        }

        private void StopTween(GameObject root)
        {
            if (!_tweens.TryGetValue(root, out Coroutine running))
                return;
            if (running != null)
                StopCoroutine(running);
            _tweens.Remove(root);
            Settle(root);
        }

        private System.Collections.IEnumerator Enter(GameObject root)
        {
            CanvasGroup group = Group(root);
            group.blocksRaycasts = true;
            for (float t = 0f; t < UITokens.Motion.PanelEnter; t += Time.unscaledDeltaTime)
            {
                float k = UITokens.Motion.EaseOut(t / UITokens.Motion.PanelEnter);
                group.alpha = k;
                root.transform.localScale = Vector3.one * Mathf.Lerp(UITokens.Motion.PanelEnterScale, 1f, k);
                yield return null;
            }
            Settle(root);
            _tweens.Remove(root);
        }

        private System.Collections.IEnumerator Exit(GameObject root)
        {
            CanvasGroup group = Group(root);
            // A panel on its way out is not clickable: no double press while it fades.
            group.blocksRaycasts = false;
            for (float t = 0f; t < UITokens.Motion.PanelExit; t += Time.unscaledDeltaTime)
            {
                group.alpha = 1f - t / UITokens.Motion.PanelExit;
                yield return null;
            }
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
