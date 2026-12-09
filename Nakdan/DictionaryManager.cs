
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace Nakdan
{
    public static class DictionaryManager
    {
        private static readonly string FilePath =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.ApplicationData),
                "Nakdan",
                "dictionary.json"
            );

        // המילון: מילה ללא ניקוד -> רשימת אפשרויות ניקוד
        public static Dictionary<string, List<string>> Words =
            new Dictionary<string, List<string>>();

        private static bool isLoaded = false;

        // טעינה אוטומטית, פעם אחת בלבד
        public static void EnsureLoaded()
        {
            if (!isLoaded)
                Load();
        }

        // הסרת ניקוד וטעמי מקרא
        public static string RemoveNikud(string word)
        {
            if (string.IsNullOrEmpty(word))
                return "";

            return Regex.Replace(
                word,
                @"[\u0591-\u05C7]",
                ""
            );
        }

        // טעינת המילון מהקובץ
        public static void Load()
        {
            Words = new Dictionary<string, List<string>>();

            try
            {
                if (File.Exists(FilePath))
                {
                    string json = File.ReadAllText(FilePath);

                    if (!string.IsNullOrWhiteSpace(json))
                    {
                        var serializer = new JavaScriptSerializer();

                        var loaded =
                            serializer.Deserialize<
                                Dictionary<string, List<string>>
                            >(json);

                        if (loaded != null)
                            Words = loaded;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "שגיאה בטעינת המילון: " + ex.Message
                );
            }
            finally
            {
                isLoaded = true;
            }
        }

        // הוספת אפשרות ניקוד למילה
        public static bool AddWord(string word, string nikud)
        {
            EnsureLoaded();

            string key = RemoveNikud(word).Trim();
            nikud = nikud?.Trim();

            if (string.IsNullOrWhiteSpace(key) ||
                string.IsNullOrWhiteSpace(nikud))
                return false;

            if (!Words.ContainsKey(key))
                Words[key] = new List<string>();

            // מניעת כפילות
            if (Words[key].Contains(nikud))
                return false;

            Words[key].Add(nikud);

            Save();

            return true;
        }

        // קבלת אפשרויות הניקוד של מילה
        public static List<string> GetWord(string word)
        {
            EnsureLoaded();

            string key = RemoveNikud(word).Trim();

            if (Words.TryGetValue(key, out var options))
                return options;

            return new List<string>();
        }

        // שמירת המילון לקובץ
        public static void Save()
        {
            EnsureLoaded();

            string folder = Path.GetDirectoryName(FilePath);

            Directory.CreateDirectory(folder);

            var serializer = new JavaScriptSerializer();

            string json = serializer.Serialize(Words);

            File.WriteAllText(FilePath, json);
        }
    }
}
