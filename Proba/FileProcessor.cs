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
    public enum FileOperationMode { None, Copy, Move }
    public enum SortingMode { KeywordsOnly }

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

    // -----------------------------------------------------------------
    // === ОСНОВНИЙ КЛАС ЛОГІКИ ===
    // -----------------------------------------------------------------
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

        public void Log(string message) => OnLogMessage?.Invoke(message);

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
            catch (Exception ex) { Log($"❌ Помилка збереження налаштувань: {ex.Message}"); }
        }

        public void ReloadAllData()
        {
            try
            {
                Settings = LoadSettings();
                LoadConfiguration();
                LoadOrganizationRules();
                Log("🔄 Всі дані та налаштування перезавантажено.");
            }
            catch (Exception ex)
            {
                Log($"❌ Помилка перезавантаження: {ex.Message}");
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
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SubFolderRules.json");
                if (File.Exists(path))
                {
                    _allSubFolderRules = JsonConvert.DeserializeObject<List<SubFolderRule>>(File.ReadAllText(path));
                    if (_allSubFolderRules == null) _allSubFolderRules = new List<SubFolderRule>();
                    Log($"✅ Завантажено {_allSubFolderRules.Count} правил підпапок.");
                }
                else
                {
                    _allSubFolderRules = new List<SubFolderRule>();
                    Log("❌ 'SubFolderRules.json' не знайдено.");
                }
            }
            catch { _allSubFolderRules = new List<SubFolderRule>(); }
        }

        private void LoadOrganizationRules()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OrganizationRules.json");
                if (File.Exists(path))
                {
                    _allOrganizationRules = JsonConvert.DeserializeObject<List<OrganizationRule>>(File.ReadAllText(path));
                    if (_allOrganizationRules == null) _allOrganizationRules = new List<OrganizationRule>();
                    Log($"✅ Завантажено {_allOrganizationRules.Count} правил організацій.");
                }
                else
                {
                    _allOrganizationRules = new List<OrganizationRule>();
                    Log("⚠️ 'OrganizationRules.json' не знайдено.");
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
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SubFolderRules.json");
                File.WriteAllText(path, JsonConvert.SerializeObject(rules, Formatting.Indented));
                Log("✅ Правила підпапок оновлено.");
            }
            catch (Exception ex) { Log($"❌ Помилка збереження папок: {ex.Message}"); }
        }

        public void SaveOrganizationRules(List<OrganizationRule> rules)
        {
            try
            {
                _allOrganizationRules = rules;
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OrganizationRules.json");
                File.WriteAllText(path, JsonConvert.SerializeObject(rules, Formatting.Indented));
                Log("✅ Правила організацій оновлено.");
            }
            catch (Exception ex) { Log($"❌ Помилка збереження організацій: {ex.Message}"); }
        }

        public void CleanupMissingOrganizations(List<OrganizationRule> currentRules)
        {
            var validNames = new HashSet<string>(currentRules.Select(r => r.Name));

            var prefsToRemove = Settings.OrganizationPreferences.Keys.Where(k => !validNames.Contains(k)).ToList();
            foreach (var key in prefsToRemove) Settings.OrganizationPreferences.Remove(key);

            var statusToRemove = Settings.TasksStatus.Keys.Where(k => !validNames.Contains(k)).ToList();
            foreach (var key in statusToRemove) Settings.TasksStatus.Remove(key);

            if (prefsToRemove.Any() || statusToRemove.Any())
            {
                SaveSettings();
                Log($"🧹 Очищено даних для {prefsToRemove.Count + statusToRemove.Count} видалених.");
            }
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
        // === ЛОГІКА (REGEX ТА БАЛИ) ===
        // -----------------------------------------------------------------
        public OrganizationRule GetOrganizationByContent(string directoryPath)
        {
            if (_allOrganizationRules == null || !_allOrganizationRules.Any()) return null;
            if (!Directory.Exists(directoryPath)) return null;

            var files = Directory.GetFiles(directoryPath, "*.*", SearchOption.TopDirectoryOnly);

            // 1. ПОШУК У НАЗВАХ ФАЙЛІВ (Regex для підрядка)
            foreach (var filePath in files)
            {
                string fileName = Path.GetFileNameWithoutExtension(filePath).ToLowerInvariant();
                foreach (var rule in _allOrganizationRules)
                {
                    foreach (var keyword in rule.Keywords)
                    {
                        string kw = keyword.Trim().ToLowerInvariant();
                        // Шукаємо точне входження, але дозволяємо символи типу №, _ тощо
                        string pattern = $@"(?<![\d\p{{L}}]){Regex.Escape(kw)}(?![\d\p{{L}}])";
                        if (Regex.IsMatch(fileName, pattern))
                        {
                            Log($"✅ Організація (назва): '{Path.GetFileName(filePath)}' -> {rule.Name}");
                            return rule;
                        }
                    }
                }
            }

            // 2. ПОШУК У ВМІСТІ
            var allFileContents = new StringBuilder();
            foreach (var filePath in files) allFileContents.Append(GetFileTextContent(filePath)).Append(" ");

            string content = allFileContents.ToString().ToLowerInvariant();
            var scores = new Dictionary<OrganizationRule, int>();

            foreach (var rule in _allOrganizationRules)
            {
                int currentScore = 0;
                foreach (string keyword in rule.Keywords)
                {
                    string kw = keyword.Trim().ToLowerInvariant();
                    string pattern = $@"(?<![\d\p{{L}}]){Regex.Escape(kw)}(?![\d\p{{L}}])";
                    currentScore += Regex.Matches(content, pattern).Count;
                }
                scores[rule] = currentScore;
            }

            // 3. БЕРЕМО НАЙКРАЩОГО (Без перевірки на конфлікти)
            var bestMatch = scores.OrderByDescending(x => x.Value).FirstOrDefault();

            if (bestMatch.Value > 0)
            {
                Log($"✅ Організація (зміст): {bestMatch.Key.Name} (Бал: {bestMatch.Value})");
                return bestMatch.Key;
            }

            Log("❌ Організацію не визначено.");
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
                        string kw = keyword.Trim().ToLower();
                        // Той самий Regex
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
            string ext = Path.GetExtension(filePath).ToLowerInvariant();
            try
            {
                switch (ext)
                {
                    case ".docx": case ".doc": case ".odt": return new Document(filePath).GetText();
                    case ".xlsx":
                    case ".xls":
                    case ".csv":
                        var wb = new Aspose.Cells.Workbook(filePath);
                        var sb = new StringBuilder();
                        foreach (Aspose.Cells.Worksheet s in wb.Worksheets)
                        {
                            if (s.Cells.MaxDataRow < 0) continue;
                            for (int r = 0; r <= s.Cells.MaxDataRow; r++) { for (int c = 0; c <= s.Cells.MaxDataColumn; c++) sb.Append(s.Cells[r, c].DisplayStringValue).Append('\t'); sb.AppendLine(); }
                        }
                        return sb.ToString();
                    case ".txt": return File.ReadAllText(filePath, Encoding.Default);
                    default: return string.Empty;
                }
            }
            catch { return string.Empty; }
        }

        public string GetUniqueFilePath(string filePath)
        {
            string dir = Path.GetDirectoryName(filePath);
            string nameNoExt = Path.GetFileNameWithoutExtension(filePath);
            string ext = Path.GetExtension(filePath);

            bool Exists(string p)
            {
                string pPlus = Path.Combine(Path.GetDirectoryName(p), "+ " + Path.GetFileName(p));
                return File.Exists(p) || Directory.Exists(p) || File.Exists(pPlus) || Directory.Exists(pPlus);
            }

            if (!Exists(filePath)) return filePath;

            int count = 1;
            string newPath;
            do
            {
                newPath = Path.Combine(dir, $"{nameNoExt} ({count}){ext}");
                count++;
            } while (Exists(newPath));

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

        public string GetNewRenamedPath(string originalPath, string subFolder, string root)
        {
            string baseName = GetBaseNameWithoutOldSuffix(Path.GetFileName(originalPath));
            string ext = Path.GetExtension(originalPath);
            string newFileName = $"{baseName}_{subFolder}{ext}";
            return GetUniqueFilePath(Path.Combine(root, subFolder, newFileName));
        }
    }

    public class SubFolderRule { public string FolderName { get; set; } public List<string> ContentKeywords { get; set; } }
    public class OrganizationRule { public string Name { get; set; } public List<string> Keywords { get; set; } }
}