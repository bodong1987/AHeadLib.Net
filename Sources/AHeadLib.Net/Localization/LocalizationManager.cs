using System;
using System.Globalization;
using System.Threading;
using AHeadLib.Net.Properties;

namespace AHeadLib.Net
{
    internal static class LocalizationManager
    {
        public const string EnglishCode = "en";
        public const string ChineseCode = "zh-CN";

        public static event EventHandler LanguageChanged;

        public static string CurrentLanguageCode { get; private set; } = EnglishCode;

        public static CultureInfo CurrentCulture { get; private set; } = CultureInfo.GetCultureInfo("en");

        public static void Initialize()
        {
            var saved = Settings.Default.Language;
            if (IsSupported(saved))
            {
                Apply(saved, persist: false);
                return;
            }

            Apply(DetectSystemLanguage(), persist: false);
        }

        public static string DetectSystemLanguage()
        {
            var uiCulture = CultureInfo.CurrentUICulture;
            if (uiCulture != null &&
                uiCulture.TwoLetterISOLanguageName.Equals("zh", StringComparison.OrdinalIgnoreCase))
            {
                return ChineseCode;
            }

            return EnglishCode;
        }

        public static void SetLanguage(string languageCode)
        {
            if (!IsSupported(languageCode))
            {
                languageCode = EnglishCode;
            }

            if (string.Equals(CurrentLanguageCode, languageCode, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            Apply(languageCode, persist: true);
            LanguageChanged?.Invoke(null, EventArgs.Empty);
        }

        public static string T(string key)
        {
            var value = UiStrings.ResourceManager.GetString(key, CurrentCulture);
            return string.IsNullOrEmpty(value) ? key : value;
        }

        public static string T(string key, params object[] args)
        {
            return string.Format(CurrentCulture, T(key), args);
        }

        private static bool IsSupported(string languageCode)
        {
            return string.Equals(languageCode, EnglishCode, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(languageCode, ChineseCode, StringComparison.OrdinalIgnoreCase);
        }

        private static void Apply(string languageCode, bool persist)
        {
            CurrentLanguageCode = string.Equals(languageCode, ChineseCode, StringComparison.OrdinalIgnoreCase)
                ? ChineseCode
                : EnglishCode;
            CurrentCulture = CultureInfo.GetCultureInfo(CurrentLanguageCode);

            Thread.CurrentThread.CurrentUICulture = CurrentCulture;
            Thread.CurrentThread.CurrentCulture = CurrentCulture;
            CultureInfo.DefaultThreadCurrentUICulture = CurrentCulture;
            CultureInfo.DefaultThreadCurrentCulture = CurrentCulture;
            UiStrings.Culture = CurrentCulture;

            if (!persist)
            {
                return;
            }

            try
            {
                Settings.Default.Language = CurrentLanguageCode;
                Settings.Default.Save();
            }
            catch
            {
                // ignored
            }
        }
    }
}
