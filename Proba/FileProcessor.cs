using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text;
using Newtonsoft.Json;
using Spire.Doc;

namespace Proba
{
    // -----------------------------------------------------------------
    // ПЕРЕРАХУВАННЯ (ENUMS)
    // -----------------------------------------------------------------

    public enum FileOperationMode
    {
        None,
        Copy,
        Move
    }

    public enum SortingMode
    {
        KeywordsOnly,
    }

    public delegate void LogEventHandler(string message);

    // -----------------------------------------------------------------
    // === КЛАСИ ДЛЯ ЗБЕРЕЖЕННЯ НАЛАШТУВАНЬ ===
    // -----------------------------------------------------------------
    public class OrgOptions
    {
        public bool Option1 { get; set; }
        public bool Option2 { get; set; }
        public bool Option3 { get; set; }
    }

    public class OrgTaskStatus
    {
        public bool IsTab1Checked { get; set; }
        public bool IsTab2Checked { get; set; }
        public string Tab2Date { get; set; }
        public bool IsTab3Checked { get; set; }
        public string Tab3Date { get; set; }
    }

    public class UserSettings
    {
        public string LastTargetPath { get; set; }
        public FileOperationMode LastFileOperation { get; set; }
        public bool LastArchiveSourceState { get; set; }
        public string DefaultPrinterName { get; set; }
        public System.Drawing.Printing.Duplex DefaultDuplex { get; set; }
        public bool DefaultFirstPageOnly { get; set; }

        public Dictionary<string, OrgOptions> OrganizationPreferences { get; set; }
        public Dictionary<string, OrgTaskStatus> TasksStatus { get; set; }

        public UserSettings()
        {
            LastTargetPath = string.Empty;
            LastFileOperation = FileOperationMode.Move;
            LastArchiveSourceState = false;
            DefaultPrinterName = null;
            DefaultDuplex = System.Drawing.Printing.Duplex.Simplex;
            DefaultFirstPageOnly = false;
            OrganizationPreferences = new Dictionary<string, OrgOptions>();
            TasksStatus = new Dictionary<string, OrgTaskStatus>();
        }
    }

    public class FileProcessor
    {
        public event LogEventHandler OnLogMessage;

        public const string OTHER_FOLDER = "Інше";

        private const string SettingsFileName = "sorter_settings.json";
        private readonly string _settingsFilePath;
        public UserSettings Settings { get; private set; }

        private List<SubFolderRule> _allSubFolderRules;
        private List<OrganizationRule> _allOrganizationRules;

        private bool _templatesLoaded = true;

        public void Log(string message)
        {
            OnLogMessage?.Invoke(message);
        }

        public FileProcessor()
        {
            Log("Ініціалізація FileProcessor...");
            _settingsFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, SettingsFileName);
            Settings = LoadSettings();
            LoadConfiguration();
            LoadOrganizationRules();
            LoadTemplateSamples();
            Log("Ініціалізація FileProcessor завершена.");
        }

        // --- НАЛАШТУВАННЯ ---
        public UserSettings LoadSettings()
        {
            try
            {
                if (File.Exists(_settingsFilePath))
                {
                    string json = File.ReadAllText(_settingsFilePath);
                    var settings = JsonConvert.DeserializeObject<UserSettings>(json);
                    Log("✅ Налаштування завантажено.");
                    return settings ?? new UserSettings();
                }
                return new UserSettings();
            }
            catch (Exception ex)
            {
                Log($"❌ Помилка налаштувань: {ex.Message}");
                return new UserSettings();
            }
        }

        public void SaveSettings()
        {
            try
            {
                string json = JsonConvert.SerializeObject(Settings, Formatting.Indented);
                File.WriteAllText(_settingsFilePath, json);
            }
            catch (Exception ex)
            {
                Log($"❌ Помилка збереження налаштувань: {ex.Message}");
            }
        }

        public List<string> GetOrganizationNames()
        {
            if (_allOrganizationRules == null) return new List<string>();
            return _allOrganizationRules.Select(r => r.Name).OrderBy(n => n).ToList();
        }

        // --- ПРАВИЛА ---
        private void LoadConfiguration()
        {
            try
            {
                string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SubFolderRules.json");
                if (File.Exists(jsonPath))
                {
                    _allSubFolderRules = JsonConvert.DeserializeObject<List<SubFolderRule>>(File.ReadAllText(jsonPath));
                    if (_allSubFolderRules == null) _allSubFolderRules = new List<SubFolderRule>();
                    Log($"✅ Завантажено {_allSubFolderRules.Count} правил підпапок.");
                }
                else
                {
                    _allSubFolderRules = new List<SubFolderRule>();
                    Log("❌ Файл 'SubFolderRules.json' не знайдено.");
                }
            }
            catch { _allSubFolderRules = new List<SubFolderRule>(); }
        }

        private void LoadOrganizationRules()
        {
            try
            {
                string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OrganizationRules.json");
                if (File.Exists(jsonPath))
                {
                    _allOrganizationRules = JsonConvert.DeserializeObject<List<OrganizationRule>>(File.ReadAllText(jsonPath));
                    if (_allOrganizationRules == null) _allOrganizationRules = new List<OrganizationRule>();
                    Log($"✅ Завантажено {_allOrganizationRules.Count} правил організацій.");
                }
                else
                {
                    _allOrganizationRules = new List<OrganizationRule>();
                    Log("⚠️ Файл 'OrganizationRules.json' не знайдено.");
                }
            }
            catch { _allOrganizationRules = new List<OrganizationRule>(); }
        }

        // --- ЗБЕРЕЖЕННЯ ПРАВИЛ ---
        public void SaveSubFolderRules(List<SubFolderRule> rules)
        {
            try
            {
                _allSubFolderRules = rules;
                string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SubFolderRules.json");
                File.WriteAllText(jsonPath, JsonConvert.SerializeObject(rules, Formatting.Indented));
                Log("✅ Правила підпапок оновлено.");
            }
            catch (Exception ex) { Log($"❌ Помилка збереження папок: {ex.Message}"); }
        }

        public void SaveOrganizationRules(List<OrganizationRule> rules)
        {
            try
            {
                _allOrganizationRules = rules;
                string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OrganizationRules.json");
                File.WriteAllText(jsonPath, JsonConvert.SerializeObject(rules, Formatting.Indented));
                Log("✅ Правила організацій оновлено.");
            }
            catch (Exception ex) { Log($"❌ Помилка збереження організацій: {ex.Message}"); }
        }

        public List<SubFolderRule> GetSubFolderRulesCopy()
        {
            string json = JsonConvert.SerializeObject(_allSubFolderRules);
            return JsonConvert.DeserializeObject<List<SubFolderRule>>(json) ?? new List<SubFolderRule>();
        }

        public List<OrganizationRule> GetOrganizationRulesCopy()
        {
            string json = JsonConvert.SerializeObject(_allOrganizationRules);
            return JsonConvert.DeserializeObject<List<OrganizationRule>>(json) ?? new List<OrganizationRule>();
        }

        private void LoadTemplateSamples() => _templatesLoaded = true;

        // -----------------------------------------------------------------
        // === ЛОГІКА ВИЗНАЧЕННЯ ОРГАНІЗАЦІЇ (ОНОВЛЕНО: Regex) ===
        // -----------------------------------------------------------------
        public OrganizationRule GetOrganizationByContent(string directoryPath)
        {
            if (_allOrganizationRules == null || !_allOrganizationRules.Any()) return null;
            if (!Directory.Exists(directoryPath)) return null;

            var files = Directory.GetFiles(directoryPath, "*.*", SearchOption.TopDirectoryOnly);

            // ======================================================
            // 1. ПРІОРИТЕТ: ШУКАЄМО У НАЗВАХ ФАЙЛІВ (Сувора відповідність)
            // ======================================================
            foreach (var filePath in files)
            {
                string fileName = Path.GetFileNameWithoutExtension(filePath).ToLowerInvariant();

                foreach (var rule in _allOrganizationRules)
                {
                    foreach (var keyword in rule.Keywords)
                    {
                        string kw = keyword.Trim().ToLowerInvariant();

                        // 🚀 ЗМІНА: Використовуємо Regex для назви файлу, 
                        // щоб 1231 знаходило у "_1231_", але не у "88123188"
                        // \p{L} = будь-яка буква, \d = цифра
                        string pattern = $@"(?<![\d\p{{L}}]){Regex.Escape(kw)}(?![\d\p{{L}}])";

                        if (Regex.IsMatch(fileName, pattern))
                        {
                            Log($"✅ Організація визначена за назвою файлу: '{Path.GetFileName(filePath)}' -> {rule.Name}");
                            return rule;
                        }
                    }
                }
            }

            // ======================================================
            // 2. ЧИТАЄМО ВМІСТ (Сувора відповідність)
            // ======================================================

            var allFileContents = new StringBuilder();
            foreach (var filePath in files)
            {
                allFileContents.Append(GetFileTextContent(filePath)).Append(" ");
            }

            string content = allFileContents.ToString().ToLowerInvariant();
            var scores = new Dictionary<OrganizationRule, int>();

            foreach (var rule in _allOrganizationRules)
            {
                int currentScore = 0;
                foreach (string keyword in rule.Keywords)
                {
                    string normalizedKeyword = keyword.Trim().ToLowerInvariant();

                    // 🚀 ЗМІНА: Паттерн, що вимагає відсутності букв/цифр з боків
                    // Дозволяє: пробіли, дужки, _, -, крапки тощо.
                    string pattern = $@"(?<![\d\p{{L}}]){Regex.Escape(normalizedKeyword)}(?![\d\p{{L}}])";

                    currentScore += Regex.Matches(content, pattern).Count;
                }
                scores[rule] = currentScore;
            }

            // ======================================================
            // 3. ПЕРЕВІРКА НА НЕОДНОЗНАЧНІСТЬ (> 1 бала)
            // ======================================================
            var highScorers = scores.Where(x => x.Value > 1).ToList();

            if (highScorers.Count > 1)
            {
                Log($"⚠️ Увага: Виявлено неоднозначність! {highScorers.Count} організації набрали > 1 бала.");
                foreach (var scorer in highScorers)
                {
                    Log($"   - {scorer.Key.Name}: {scorer.Value} балів");
                }
                Log("➡️ Файл буде переміщено в 'невідома_організація'.");
                return null;
            }

            var bestMatch = scores.OrderByDescending(x => x.Value).FirstOrDefault();

            if (bestMatch.Value > 0)
            {
                Log($"✅ Організація визначена за змістом: {bestMatch.Key.Name} (Бал: {bestMatch.Value})");
                return bestMatch.Key;
            }

            Log("❌ Організацію не визначено (0 балів).");
            return null;
        }

        public SubFolderRule GetSubFolderByContent(string content, SortingMode mode)
        {
            if (string.IsNullOrWhiteSpace(content)) return null;
            string normalizedContent = content.ToLower();

            if (_allSubFolderRules != null)
            {
                foreach (var subRule in _allSubFolderRules)
                {
                    if (subRule.ContentKeywords == null) continue;
                    foreach (string keyword in subRule.ContentKeywords)
                    {
                        // Для папок теж використовуємо цей "розумний" пошук
                        string kw = keyword.Trim().ToLower();
                        string pattern = $@"(?<![\d\p{{L}}]){Regex.Escape(kw)}(?![\d\p{{L}}])";

                        if (Regex.IsMatch(normalizedContent, pattern))
                        {
                            Log($"    ✅ Тип: {subRule.FolderName} (Ключ: '{keyword}').");
                            return subRule;
                        }
                    }
                }
            }
            return null;
        }

        public string GetFileTextContent(string filePath)
        {
            if (!File.Exists(filePath)) return string.Empty;
            string extension = Path.GetExtension(filePath).ToLowerInvariant();

            try
            {
                switch (extension)
                {
                    case ".docx":
                    case ".doc":
                    case ".odt":
                        return new Document(filePath).GetText();

                    case ".xlsx":
                    case ".xls":
                    case ".csv":
                        var workbook = new Aspose.Cells.Workbook(filePath);
                        var excelText = new StringBuilder();
                        foreach (Aspose.Cells.Worksheet sheet in workbook.Worksheets)
                        {
                            if (sheet.Cells.MaxDataRow < 0) continue;
                            for (int r = 0; r <= sheet.Cells.MaxDataRow; r++)
                            {
                                for (int c = 0; c <= sheet.Cells.MaxDataColumn; c++)
                                    excelText.Append(sheet.Cells[r, c].DisplayStringValue).Append('\t');
                                excelText.AppendLine();
                            }
                        }
                        return excelText.ToString();

                    case ".txt":
                        return File.ReadAllText(filePath, Encoding.Default);

                    default:
                        return string.Empty;
                }
            }
            catch (Exception ex)
            {
                Log($"❌ Помилка тексту '{Path.GetFileName(filePath)}': {ex.Message}");
                return string.Empty;
            }
        }

        public string GetUniqueFilePath(string filePath)
        {
            if (!File.Exists(filePath) && !Directory.Exists(filePath)) return filePath;
            string dir = Path.GetDirectoryName(filePath);
            string name = Path.GetFileNameWithoutExtension(filePath);
            string ext = Path.GetExtension(filePath);
            int count = 1;
            string newPath;
            do
            {
                newPath = Path.Combine(dir, $"{name} ({count}){ext}");
                count++;
            } while (File.Exists(newPath) || Directory.Exists(newPath));
            return newPath;
        }

        public List<SubFolderRule> GetSubFolderRules() => _allSubFolderRules != null ? new List<SubFolderRule>(_allSubFolderRules) : new List<SubFolderRule>();

        private string GetBaseNameWithoutOldSuffix(string fileName)
        {
            string name = Path.GetFileNameWithoutExtension(fileName);
            if (name.StartsWith("+ ")) name = name.Substring(2);
            int idx = name.IndexOf('_');
            return (idx > 0) ? name.Substring(0, idx).Trim() : name.Trim();
        }

        public string GetNewRenamedPath(string originalPath, string newSubfolderName, string targetRootPath)
        {
            string baseName = GetBaseNameWithoutOldSuffix(Path.GetFileName(originalPath));
            string extension = Path.GetExtension(originalPath);
            string newFileName = $"{baseName}_{newSubfolderName}{extension}";
            return GetUniqueFilePath(Path.Combine(targetRootPath, newSubfolderName, newFileName));
        }
        public void CleanupMissingOrganizations(List<OrganizationRule> currentRules)
        {
            // Створюємо список актуальних назв організацій
            var validNames = new HashSet<string>(currentRules.Select(r => r.Name));

            // 1. Знаходимо ключі, яких більше немає в списку правил (для Preferences)
            var prefsToRemove = Settings.OrganizationPreferences.Keys
                                .Where(k => !validNames.Contains(k))
                                .ToList();

            // Видаляємо старі налаштування
            foreach (var key in prefsToRemove)
            {
                Settings.OrganizationPreferences.Remove(key);
            }

            // 2. Знаходимо ключі, яких більше немає (для TasksStatus)
            var statusToRemove = Settings.TasksStatus.Keys
                                 .Where(k => !validNames.Contains(k))
                                 .ToList();

            // Видаляємо старі статуси (галочки в таблицях)
            foreach (var key in statusToRemove)
            {
                Settings.TasksStatus.Remove(key);
            }

            // Зберігаємо чистий файл налаштувань
            SaveSettings();
            Log($"🧹 Очищено даних для {prefsToRemove.Count + statusToRemove.Count} видалених організацій.");
        }

        public void ReloadAllData()
        {
            try
            {
                // 1. Перечитуємо налаштування (галочки, шляхи)
                Settings = LoadSettings();

                // 2. Перечитуємо правила (SubFolderRules.json)
                LoadConfiguration();

                // 3. Перечитуємо організації (OrganizationRules.json)
                LoadOrganizationRules();

                Log("🔄 Всі дані та налаштування перезавантажено з файлів.");
            }
            catch (Exception ex)
            {
                Log($"❌ Помилка перезавантаження: {ex.Message}");
            }
        }

    }

    public class SubFolderRule { public string FolderName { get; set; } public List<string> ContentKeywords { get; set; } }
    public class OrganizationRule { public string Name { get; set; } public List<string> Keywords { get; set; } }
}