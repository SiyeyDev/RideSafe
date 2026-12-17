using UnityEngine;

namespace RideSafe.Encounters
{
    /// <summary>
    /// Retroalimentación de un error de práctica. Key es la clave de I2; los textos, la versión ES. Solo dice qué hizo
    /// el alumno: qué debía hacer y por qué van en el vídeo del evento (Esteban, 15-12).
    /// </summary>
    [CreateAssetMenu(menuName = "RideSafe/Encounters/Feedback")]
    public class EncounterFeedbackSO : ScriptableObject
    {
        public string Key;
        [TextArea] public string WhatYouDid;
        [Tooltip("Confirmación breve cuando lo hace bien (solo práctica). Vacío: no se confirma.")]
        [TextArea] public string WellDone;
    }
}
