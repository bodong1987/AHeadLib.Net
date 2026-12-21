using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using AHeadLib.Net.Properties;

namespace AHeadLib.Net
{
    internal static class LocalizationManager
    {
        public const string EnglishCode = "en";
        public const string ChineseCode = "zh-CN";

        private static readonly Dictionary<string, Dictionary<string, string>> Tables =
            new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

        public static event EventHandler LanguageChanged;

        public static string CurrentLanguageCode { get; private set; } = EnglishCode;

        public static CultureInfo CurrentCulture { get; private set; } = CultureInfo.GetCultureInfo("en");

        public static void Initialize()
        {
            LoadTables();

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
            if (Tables.TryGetValue(CurrentLanguageCode, out var table) &&
                table.TryGetValue(key, out var value) &&
                !string.IsNullOrEmpty(value))
            {
                return value;
            }

            if (Tables.TryGetValue(EnglishCode, out var fallback) &&
                fallback.TryGetValue(key, out var english) &&
                !string.IsNullOrEmpty(english))
            {
                return english;
            }

            return key;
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

        private static void LoadTables()
        {
            if (Tables.Count > 0)
            {
                return;
            }

            Tables[EnglishCode] = LoadTable("AHeadLib.Net.Localization.en.json");
            Tables[ChineseCode] = LoadTable("AHeadLib.Net.Localization.zh-CN.json");
        }

        private static Dictionary<string, string> LoadTable(string resourceName)
        {
            var assembly = Assembly.GetExecutingAssembly();
            using (var stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                {
                    throw new InvalidOperationException("Missing language resource: " + resourceName);
                }

                using (var reader = new StreamReader(stream, Encoding.UTF8))
                {
                    var json = reader.ReadToEnd();
                    var serializer = new JavaScriptSerializer();
                    var table = serializer.Deserialize<Dictionary<string, string>>(json);
                    return table ?? new Dictionary<string, string>(StringComparer.Ordinal);
                }
            }
        }
    }
}
