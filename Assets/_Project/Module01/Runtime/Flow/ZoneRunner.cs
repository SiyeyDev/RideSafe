using System;
using System.Collections.Generic;
using Cachacos;
using UnityEngine;
using RideSafe.TaskSequence;
using EntityId = RideSafe.TaskSequence.EntityId;

namespace RideSafe.Module01
{
    /// <summary>
    /// Conecta una zona con la mecánica: cada entidad de la zona, al confirmarse,
    /// abre el inspector; aceptar registra en el libro y añade a la lista lateral.
    /// <para>
    /// La zona termina cuando el aprendiz ha resuelto todos sus elementos, no cuando
    /// acierta: aquí nada juzga. El juicio ocurre al enviar la sección.
    /// </para>
    /// <para>
    /// El libro acumula entre zonas porque la sección entera es una sola entrega;
    /// lo que se limpia al cambiar de zona es qué elementos quedan por resolver.
    /// </para>
    /// </summary>
    [AddComponentMenu("RideSafe/Module 01/Zone Runner")]
    public class ZoneRunner : MonoBehaviour
    {
        [SerializeField] private ItemInspector _inspector;
        [SerializeField] private Module01Binding _binding;

        private readonly List<WorldObjectTaskEntity> _entities = new List<WorldObjectTaskEntity>();
        private readonly HashSet<string> _resolved = new HashSet<string>();
        private ZoneSO _zone;
        // La última zona de verdad (no null): lo resuelto se conserva mientras no cambie (reunión 09-12).
        private ZoneSO _resolvedZone;
        private WorldObjectTaskEntity _focus;
        private ILocalizationProvider _localization;
        private bool _subscribed;
        private bool _listSubscribed;

        public SelectionLedger Ledger { get; } = new SelectionLedger();
        public ZoneSO CurrentZone => _zone;

        public event Action<ZoneSO> ZoneCompleted;

        /// <summary>Un elemento entra en la lista, sea bueno o malo. No salta al quitarlo.</summary>
        public event Action<SafetyItemSO> Selected;

        private void Awake()
        {
            _localization = ServiceLocator.Instance.RequestService<ILocalizationProvider>();
            // Repetir la sección o pasar a la siguiente vacía el libro, y con él los ✓.
            Ledger.Cleared += _resolved.Clear;
            Subscribe();
        }

        private void OnEnable() => Subscribe();

        private void OnDisable() => Unsubscribe();

        private void Subscribe()
        {
            if (_subscribed || _inspector == null)
                return;
            _inspector.Accepted += HandleAccepted;
            _inspector.Declined += HandleDeclined;
            _inspector.Presenting += HideMarkersWhileInspecting;
            _inspector.Dismissed += ShowMarkersAgain;
            _subscribed = true;
        }

        private void Unsubscribe()
        {
            if (!_subscribed || _inspector == null)
                return;
            _inspector.Accepted -= HandleAccepted;
            _inspector.Declined -= HandleDeclined;
            _inspector.Presenting -= HideMarkersWhileInspecting;
            _inspector.Dismissed -= ShowMarkersAgain;
            _subscribed = false;
        }

        public void Begin(ZoneSO zone)
        {
            _zone = zone;
            // Los ✓ del vehículo se quedan siempre (reunión 09-12): salir a «enviar» y volver con
            // «seguir revisando» no los borra. Otra zona sí empieza de cero.
            if (zone != null && zone != _resolvedZone)
            {
                _resolved.Clear();
                _resolvedZone = zone;
            }
            Subscribe();
            Rebind();
            if (!_listSubscribed && _binding != null && _binding.PreparationList != null)
            {
                _binding.PreparationList.onItemRemoved.AddListener(RemoveSelection);
                _listSubscribed = true;
            }
        }

        /// <summary>Pregunta del popup cuando el elemento ya está elegido.</summary>
        public const string RemoveQuestionKey = "M1/Remove_Question";


        private void RemoveSelection(string id) => Ledger.Remove(id);
        private void OnDestroy()
        {
            if (_listSubscribed && _binding != null && _binding.PreparationList != null)
                _binding.PreparationList.onItemRemoved.RemoveListener(RemoveSelection);
        }

        private void Rebind()
        {
            foreach (WorldObjectTaskEntity entity in _entities)
            {
                if (entity != null)
                {
                    entity.SelectionConfirmed -= HandleEntityConfirmed;
                    entity.FocusChanged -= HandleEntityFocus;
                    Mark(entity, highlighted: false);
                }
            }
            _entities.Clear();
            _focus = null;

            if (_zone == null)
                return;

            TaskContextService registry = ServiceLocator.Instance.RequestService<TaskContextService>();
            if (registry == null)
                return;

            for (int i = 0; i < _zone.Items.Count; i++)
            {
                SafetyItemSO item = _zone.Items[i];
                // En la zona fundida del vehículo, la entidad conserva el id de su zona de origen.
                EntityId id = new EntityId($"module01.{_zone.EntityZoneId(i)}.{item.ItemId}");
                if (!registry.TryGetEntity(id, out WorldObjectTaskEntity entity))
                    continue;
                entity.SelectionConfirmed += HandleEntityConfirmed;
                entity.FocusChanged += HandleEntityFocus;
                _entities.Add(entity);
                // Cada aviso con nombre enseña el exacto de su elemento al apuntarlo (T5, G3).
                foreach (IInspectionLabel label in entity.GetComponents<IInspectionLabel>())
                    label.SetLabel(item.NameKey);
                // Solo se encienden los puntos de la zona en curso: si se vieran todos, ninguno
                // diria "este".
                Mark(entity, highlighted: true);
                if (_resolved.Contains(item.ItemId))
                    foreach (IInspectionCue cue in entity.GetComponents<IInspectionCue>())
                        cue.SetResolved(true);
            }

            // Si se entra con el puntero ya encima de un punto, ese es el foco.
            foreach (WorldObjectTaskEntity entity in _entities)
                if (entity.IsFocused)
                {
                    ApplyFocus(entity);
                    break;
                }
        }

        /// <summary>
        /// Jerarquía del foco (G8): con un punto apuntado, los demás de la estación se atenúan al
        /// instante; al soltarlo vuelven. Con dos manos manda la última que entra, y si suelta, la
        /// que siga dentro.
        /// </summary>
        private void HandleEntityFocus(ITaskEntity entity, bool focused)
        {
            if (!(entity is WorldObjectTaskEntity world))
                return;
            if (focused)
            {
                ApplyFocus(world);
                return;
            }
            if (world != _focus)
                return;
            _focus = null;
            foreach (WorldObjectTaskEntity other in _entities)
                if (other != null && other != world && other.IsFocused)
                {
                    ApplyFocus(other);
                    return;
                }
            DimAllBut(null);
        }

        private void ApplyFocus(WorldObjectTaskEntity entity)
        {
            _focus = entity;
            DimAllBut(entity);
        }

        private void DimAllBut(WorldObjectTaskEntity focus)
        {
            foreach (WorldObjectTaskEntity entity in _entities)
            {
                if (entity == null)
                    continue;
                foreach (IInspectionCue cue in entity.GetComponents<IInspectionCue>())
                    cue.SetDimmed(focus != null && entity != focus);
            }
        }

        private void HideMarkersWhileInspecting(SafetyItemSO _) => ObscureMarkers(true);

        private void ShowMarkersAgain() => ObscureMarkers(false);

        /// <summary>
        /// Aparta los signos de la zona mientras hay un objeto en el pedestal. El popup de
        /// confirmación ocupa el centro y los marcadores viven en la capa de overlay, así que
        /// sin esto se le cruzan por encima: medido, uno se montaba sobre la pregunta.
        /// </summary>
        private void ObscureMarkers(bool value)
        {
            foreach (WorldObjectTaskEntity entity in _entities)
            {
                if (entity == null)
                    continue;
                foreach (IInspectionCue cue in entity.GetComponents<IInspectionCue>())
                    cue.SetObscured(value);
            }
        }

        /// <summary>
        /// Pone el punto en su estado, avisando por igual al signo de exclamación y al contorno
        /// de la pieza: cuál de los dos hay depende del vehículo, y eso no es cosa del
        /// recorrido. Silencioso cuando no hay ninguno: los elementos de protección personal no
        /// llevan aviso, y no es un fallo.
        /// </summary>
        private static void Mark(WorldObjectTaskEntity entity, bool highlighted)
        {
            if (entity == null)
                return;
            foreach (IInspectionCue cue in entity.GetComponents<IInspectionCue>())
            {
                // Se limpia el "resuelto" tanto al entrar como al salir de la zona: un punto
                // marcado en verde de una zona anterior se queda visible y, al girar el
                // vehiculo, acaba cruzandose con el punto que toca revisar ahora. El aviso
                // habla de la zona en curso y de ninguna otra.
                // Y sin foco, etiqueta ni atenuado colgados de la estación anterior (T5, paso 5).
                cue.SetDimmed(false);
                cue.SetFocused(highlighted && entity.IsFocused);
                cue.SetHighlighted(highlighted);
                cue.SetResolved(false);
            }
        }

        private void HandleEntityConfirmed(ITaskEntity entity)
        {
            if (_inspector == null || _inspector.IsPresenting || _zone == null)
                return;
            if (!(entity is WorldObjectTaskEntity world))
                return;

            foreach (SafetyItemSO item in _zone.Items)
            {
                if (item.ItemId == world.ItemId)
                {
                    // De donde copia el pedestal: la pieza del vehiculo cuando la hay, y si
                    // no el propio objeto de la escena —el EPP de la mesa—. Antes se pasaba
                    // solo la pieza, asi que los EPP caian al prefab del catalogo y salian con
                    // otra pose que la de la mesa.
                    // Ya elegido: la pregunta es si quitarlo, no si anadirlo.
                    bool chosen = Ledger.Contains(item.ItemId);
                    string question = chosen ? RemoveQuestionKey : null;
                    // Un punto del vehiculo ensena exactamente las piezas que se delinean, sin lo
                    // que cuelga de ellas (Cindy, 2026-10-21).
                    InspectionHighlight highlight = world.GetComponent<InspectionHighlight>();
                    // Con modelo propio del podio (los frenos de la bici: el manubrio entero), ese
                    // modelo, delineando en él lo mismo que en el vehículo.
                    GameObject shown;
                    (float yaw, float size, float tilt) = highlight != null ? highlight.PodiumPose : (0f, 0f, 0f);
                    if (highlight != null && highlight.PodiumModel != null)
                    {
                        shown = _inspector.PresentModel(item, highlight.PodiumModel, question, size);
                        // Solo lo que el perfil declara (revisión 24-11, T7): las manetas de los frenos y
                        // el kit de arrastre; lo demás del podio no se resalta, ya se mueve (PO, 2026-11-19).
                        if (highlight.PodiumOutlineParts.Count > 0)
                            highlight.OutlinePodium(shown, highlight.PodiumOutlineParts);
                    }
                    else if (highlight != null && highlight.Parts.Count > 0)
                        shown = _inspector.PresentParts(item, highlight.Parts, question, size);
                    else
                        shown = _inspector.Present(item, world.transform, question);
                    // Las piezas del vehículo se mueven en el podio (Excel 11-13); los EPP no.
                    if (item.ItemId.StartsWith("point_"))
                        PodiumAnimation.Attach(shown, item.ItemId, _inspector, yaw, tilt);
                    return;
                }
            }
        }

        /// <summary>
        /// El «sí» del popup. Sobre un elemento que ya está elegido significa <b>quitarlo</b>:
        /// el cliente pidió el 2026-10-16 que el EPP elegido se quede en la mesa marcado en
        /// verde y que volver a pulsarlo permita deshacer la elección.
        /// </summary>
        private void HandleAccepted(SafetyItemSO item)
        {
            if (Ledger.Contains(item.ItemId))
            {
                Ledger.Remove(item.ItemId);
                if (_binding != null && _binding.PreparationList != null)
                    _binding.PreparationList.RemoveItem(item.ItemId);
                MarkResolved(item);
                return;
            }

            Ledger.Add(item.ItemId);

            if (_binding != null && _binding.PreparationList != null)
            {
                string label = _localization != null ? _localization.GetTranslation(item.NameKey) : item.NameKey;
                _binding.PreparationList.AddItem(item.ItemId, label);
            }

            Selected?.Invoke(item);
            MarkResolved(item);
        }

        private void HandleDeclined(SafetyItemSO item) => MarkResolved(item);

        private void MarkResolved(SafetyItemSO item)
        {
            if (_zone == null)
                return;

            foreach (WorldObjectTaskEntity entity in _entities)
            {
                if (entity == null || entity.ItemId != item.ItemId)
                    continue;
                foreach (IInspectionCue cue in entity.GetComponents<IInspectionCue>())
                    cue.SetResolved(true);
            }

            if (!_resolved.Add(item.ItemId))
                return;
            if (_resolved.Count >= _zone.Items.Count)
                ZoneCompleted?.Invoke(_zone);
        }

        /// <summary>Solo para tests: un elemento entra en la lista sin pasar por el popup.</summary>
        public void RaiseSelectedForTests(SafetyItemSO item) => Selected?.Invoke(item);

        /// <summary>Solo para tests: inyecta las dependencias sin pasar por el inspector.</summary>
        public void ConfigureForTests(ItemInspector inspector, Module01Binding binding)
        {
            Unsubscribe();
            _inspector = inspector;
            _binding = binding;
            Subscribe();
        }
    }
}
