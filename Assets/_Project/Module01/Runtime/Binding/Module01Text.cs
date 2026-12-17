using Cachacos;
using RideSafe.UI;
using TMPro;
using UnityEngine;
namespace RideSafe.Module01
{
    [RequireComponent(typeof(TMP_Text))]
    public class Module01Text : MonoBehaviour
    {
        [SerializeField] private string _key;
        // Para textos con números (el puntaje bajo «¡Felicitaciones!»): se vuelven a formatear al cambiar de idioma.
        private object[] _args;
        public void Configure(string key, params object[] args) { _key = key; _args = args; if (Application.isPlaying) Refresh(); }
        private void OnEnable() { _provider = UIText.ListenForLanguage(Refresh); Refresh(); }
        private void OnDisable() { if (_provider != null) _provider.LanguageChanged -= Refresh; }
        private ILocalizationProvider _provider;
        private void Refresh()
        {
            string text = UIText.Resolve(_key);
            GetComponent<TMP_Text>().text = _args != null && _args.Length > 0 ? string.Format(text, _args) : text;
        }
    }
}
