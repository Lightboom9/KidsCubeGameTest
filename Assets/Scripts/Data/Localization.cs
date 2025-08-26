using SimpleJSON;
using UnityEngine;

namespace KCGT.Data
{
    /// <summary>
    /// Отвечает за локализацию. Если бы были настройки, то также была бы смена языка.
    /// </summary>
    public class Localization
    {
        private string _currentLanguage;
        private JSONNode _loadedLanguage;

        public Localization()
        {
            SwitchLanguage(GetSavedOrDefaultLanguage());
        }

        public string GetTermTranslation(string term)
        {
            if (_loadedLanguage == null || !_loadedLanguage.HasKey(term))
            {
                Debug.LogWarning($"No {_currentLanguage} translation found for term {term}");

                return term;
            }

            return _loadedLanguage[term].Value;
        }

        private void SwitchLanguage(string language)
        {
            _currentLanguage = language;

            var filePath = $"Localization/{GetLanguageFileName()}";
            var file = Resources.Load<TextAsset>(filePath);

            _loadedLanguage = JSON.Parse(file.text);
        }

        private string GetLanguageFileName()
        {
            switch (_currentLanguage)
            {
                case "Russian": return "LangRu";
            }

            Debug.LogError($"Unknown language {_currentLanguage}.");

            return string.Empty;
        }

        private string GetSavedOrDefaultLanguage()
        {
            // Тут могло бы быть определение языка по системе, и его подгрузка есть префов.
            // Но т.к. в тестовом язык только один, этого решил не делать.

            return "Russian";
        }
    }
}