namespace RideSafe.Encounters
{
    /// <summary>
    /// Lo que el sistema de eventos le pide a la interfaz (la hace Cindy). Recibe textos ya resueltos; la
    /// confirmación se lee con tiempo sin escalar porque la escena está congelada.
    /// </summary>
    public interface IEncounterPresenter
    {
        void ShowTrainingFeedback(string whatYouDid, string whatToDo, string why);
        void ShowAccident(string message);
        /// <summary>Confirma lo que hizo bien sin congelar ni pedir nada: se va sola a los pocos segundos.</summary>
        void ShowConfirmation(string message);
        void Hide();
        bool Visible { get; }
        bool ConfirmPressed { get; }
    }
}
