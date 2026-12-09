using UnityEngine;

namespace RideSafe.Encounters
{
    /// <summary>Retroalimentación de un error de entrenamiento. Key es la clave de I2; los textos, la versión ES.</summary>
    [CreateAssetMenu(menuName = "RideSafe/Encounters/Feedback")]
    public class EncounterFeedbackSO : ScriptableObject
    {
        public string Key;
        [TextArea] public string WhatYouDid;
        [TextArea] public string WhatToDo;
        [TextArea] public string Why;
        [Tooltip("Confirmación breve cuando lo hace bien (solo entrenamiento). Vacío: no se confirma.")]
        [TextArea] public string WellDone;
    }
}
