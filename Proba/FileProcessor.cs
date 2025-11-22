using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text;
using Newtonsoft.Json;
// using Aspose.Cells.Rendering; // ⬅️ ВИДАЛЕНО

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
    // === КЛАС ДЛЯ ЗБЕРЕЖЕННЯ НАЛАШТУВАНЬ ===
    // -----------------------------------------------------------------

    public class OrgOptions
    {
        public bool Option1 { get; set; }
        public bool Option2 { get; set; }
        public bool Option3 { get; set; }
    }

    public class UserSettings
    {
        // Налаштування з Form1
        public string LastTargetPath { get; set; }
        public FileOperationMode LastFileOperation { get; set; }
        public bool LastArchiveSourceState { get; set; }

        // Налаштування за замовчуванням для PrintOptionsForm
        public string DefaultPrinterName { get; set; }
        public System.Drawing.Printing.Duplex DefaultDuplex { get; set; }
        public bool DefaultFirstPageOnly { get; set; }

        public Dictionary<string, OrgOptions> OrganizationPreferences { get; set; }

        /// <summary>
        /// Конструктор, який встановлює "заводські" налаштування
        /// </summary>
        public UserSettings()
        {
            LastTargetPath = string.Empty;
            LastFileOperation = FileOperationMode.Move; // Стандартно
            LastArchiveSourceState = false;

            // Налаштування друку за замовчуванням
            DefaultPrinterName = null;
            DefaultDuplex = System.Drawing.Printing.Duplex.Simplex; // Односторонній
            DefaultFirstPageOnly = false;

            OrganizationPreferences = new Dictionary<string, OrgOptions>();

        }
    }


    public class FileProcessor
    {
        public event LogEventHandler OnLogMessage;

        public const string OTHER_FOLDER = "Інше";

        // --- НАЛАШТУВАННЯ ---
        private const string SettingsFileName = "sorter_settings.json";
        private readonly string _settingsFilePath;
        public UserSettings Settings { get; private set; }
        // --------------------

        private List<SubFolderRule> _allSubFolderRules;
        private List<OrganizationRule> _allOrganizationRules;

        private bool _templatesLoaded = true;

        public void Log(string message)
        {
            OnLogMessage?.Invoke(message);
        }

        public List<string> GetOrganizationNames()
        {
            if (_allOrganizationRules == null) return new List<string>();
            return _allOrganizationRules.Select(r => r.Name).OrderBy(n => n).ToList();
        }
        public FileProcessor()
        {
            Log("Ініціалізація FileProcessor...");

            // Ініціалізація шляху до налаштувань
            _settingsFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, SettingsFileName);

            // Завантаження налаштувань
            Settings = LoadSettings();

            LoadConfiguration();
            LoadOrganizationRules();
            LoadTemplateSamples();
            Log("Ініціалізація FileProcessor завершена.");
        }

        // -----------------------------------------------------------------
        // === МЕТОДИ ЗАВАНТАЖЕННЯ ТА ЗБЕРЕЖЕННЯ НАЛАШТУВАНЬ ===
        // -----------------------------------------------------------------

        public UserSettings LoadSettings()
        {
            try
            {
                if (File.Exists(_settingsFilePath))
                {
                    string json = File.ReadAllText(_settingsFilePath);
                    var settings = JsonConvert.DeserializeObject<UserSettings>(json);
                    Log("✅ Налаштування користувача завантажено.");
                    return settings ?? new UserSettings();
                }
                else
                {
                    Log("ℹ️ Файл налаштувань не знайдено. Використовуються стандартні.");
                    return new UserSettings();
                }
            }
            catch (Exception ex)
            {
                Log($"❌ Помилка завантаження налаштувань: {ex.Message}. Скинуто до стандартних.");
                return new UserSettings();
            }
        }

        public void SaveSettings()
        {
            try
            {
                string json = JsonConvert.SerializeObject(Settings, Formatting.Indented);
                File.WriteAllText(_settingsFilePath, json);
                // Log("✅ Налаштування збережено."); 
            }
            catch (Exception ex)
            {
                Log($"❌ Помилка збереження налаштувань: {ex.Message}");
            }
        }

        // -----------------------------------------------------------------
        // ... (Решта методів без змін: LoadConfiguration, LoadOrganizationRules, GetOrganizationByContent...) ...
        // -----------------------------------------------------------------

        private void LoadConfiguration()
        {
            try
            {
                string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SubFolderRules.json");
                if (File.Exists(jsonPath))
                {
                    string jsonContent = File.ReadAllText(jsonPath);
                    _allSubFolderRules = JsonConvert.DeserializeObject<List<SubFolderRule>>(jsonContent);
                    if (_allSubFolderRules == null) _allSubFolderRules = new List<SubFolderRule>();
                    Log($"✅ Завантажено {_allSubFolderRules.Count} правил підпапок.");
                }
                else
                {
                    _allSubFolderRules = new List<SubFolderRule>();
                    Log("❌ Помилка: Файл конфігурації 'SubFolderRules.json' не знайдено.");
                }
            }
            catch (Exception ex)
            {
                _allSubFolderRules = new List<SubFolderRule>();
                Log($"❌ Помилка завантаження конфігурації підпапок: {ex.Message}");
            }
        }

        private void LoadOrganizationRules()
        {
            try
            {
                string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OrganizationRules.json");
                if (File.Exists(jsonPath))
                {
                    string jsonContent = File.ReadAllText(jsonPath);
                    _allOrganizationRules = JsonConvert.DeserializeObject<List<OrganizationRule>>(jsonContent);

                    if (_allOrganizationRules == null)
                    {
                        _allOrganizationRules = new List<OrganizationRule>();
                    }

                    Log($"✅ Завантажено {_allOrganizationRules.Count} правил організацій.");
                }
                else
                {
                    _allOrganizationRules = new List<OrganizationRule>();
                    Log("⚠️ Попередження: Файл конфігурації 'OrganizationRules.json' не знайдено.");
                }
            }
            catch (Exception ex)
            {
                _allOrganizationRules = new List<OrganizationRule>();
                Log($"❌ Помилка завантаження правил організацій: {ex.Message}");
            }
        }

        private void LoadTemplateSamples()
        {
            Log("ℹ️ Режим сортування: Використовуються лише статичні ключові слова. Завантаження шаблонів пропущено.");
            _templatesLoaded = true;
        }

        public OrganizationRule GetOrganizationByContent(string directoryPath)
        {
            if (_allOrganizationRules == null || !_allOrganizationRules.Any())
            {
                Log("⚠️ Умова: Список правил організацій порожній.");
                return null;
            }
            if (!Directory.Exists(directoryPath))
            {
                Log("⚠️ Умова: Тимчасова папка не існує.");
                return null;
            }

            int maxScore = 0;
            OrganizationRule bestMatch = null;
            var allFileContents = new System.Text.StringBuilder();

            foreach (var filePath in Directory.GetFiles(directoryPath, "*.*", SearchOption.TopDirectoryOnly))
            {
                string fileContent = GetFileTextContent(filePath);
                allFileContents.Append(fileContent).Append(" ");
            }

            string content = allFileContents.ToString().ToLowerInvariant();

            foreach (var rule in _allOrganizationRules)
            {
                int currentScore = 0;
                foreach (string keyword in rule.Keywords)
                {
                    string normalizedKeyword = keyword.Trim().ToLowerInvariant();
                    string pattern = @"\b" + Regex.Escape(normalizedKeyword) + @"\b";
                    int matches = Regex.Matches(content, pattern).Count;
                    currentScore += matches;
                }

                Log($"    Організація '{rule.Name}': Загальний бал = {currentScore}");

                if (currentScore > maxScore)
                {
                    maxScore = currentScore;
                    bestMatch = rule;
                }
            }

            if (maxScore > 0)
            {
                Log($"✅ Організація визначена: {bestMatch.Name} (Бал: {maxScore})");
                return bestMatch;
            }

            Log("❌ Організацію не визначено (бал 0). Буде використано 'невідома_організація'.");
            return null;
        }

        public SubFolderRule GetSubFolderByContent(string content, SortingMode mode)
        {
            if (!_templatesLoaded) LoadTemplateSamples();
            if (string.IsNullOrWhiteSpace(content)) return null;

            string normalizedContent = content.ToLower();

            if (_allSubFolderRules != null)
            {
                foreach (var subRule in _allSubFolderRules)
                {
                    if (subRule.ContentKeywords == null) continue;

                    foreach (string keyword in subRule.ContentKeywords)
                    {
                        string normalizedKeyword = keyword.Trim().ToLower();
                        string pattern = @"\b" + Regex.Escape(normalizedKeyword) + @"\b";

                        if (Regex.IsMatch(normalizedContent, pattern))
                        {
                            Log($"    ✅ Тип визначено (Статичне Ключове слово): {subRule.FolderName} (Ключ: '{keyword}').");
                            return subRule;
                        }
                    }
                }
            }

            Log("    ❌ Тип не визначено. Буде використано 'Інше'.");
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
                        var wordDoc = new Aspose.Words.Document(filePath);
                        return wordDoc.GetText();

                    case ".xlsx":
                    case ".xls":
                    case ".csv":
                    case ".ods":
                        var workbook = new Aspose.Cells.Workbook(filePath);
                        var excelText = new StringBuilder();
                        foreach (Aspose.Cells.Worksheet sheet in workbook.Worksheets)
                        {
                            if (sheet.Cells.MaxDataRow < 0 || sheet.Cells.MaxDataColumn < 0) continue;
                            for (int r = 0; r <= sheet.Cells.MaxDataRow; r++)
                            {
                                for (int c = 0; c <= sheet.Cells.MaxDataColumn; c++)
                                {
                                    Aspose.Cells.Cell cell = sheet.Cells[r, c];
                                    excelText.Append(cell.DisplayStringValue).Append('\t');
                                }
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
                Log($"❌ Помилка вилучення контенту з '{Path.GetFileName(filePath)}' ({extension}): {ex.Message}");
                return string.Empty;
            }
        }

        public string GetUniqueFilePath(string filePath)
        {
            if (!File.Exists(filePath) && !Directory.Exists(filePath))
                return filePath;

            string directory = Path.GetDirectoryName(filePath);
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filePath);
            string extension = Path.GetExtension(filePath);
            int count = 1;
            string newPath;

            do
            {
                string tempFileName = $"{fileNameWithoutExtension} ({count}){extension}";
                newPath = Path.Combine(directory, tempFileName);
                count++;
            }
            while (File.Exists(newPath) || Directory.Exists(newPath));

            return newPath;
        }

        public List<SubFolderRule> GetSubFolderRules()
        {
            if (_allSubFolderRules == null)
            {
                return new List<SubFolderRule>();
            }
            return new List<SubFolderRule>(_allSubFolderRules);
        }

        private string GetBaseNameWithoutOldSuffix(string fileName)
        {
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
            if (fileNameWithoutExt.StartsWith("+ ")) fileNameWithoutExt = fileNameWithoutExt.Substring(2);
            int firstUnderscoreIndex = fileNameWithoutExt.IndexOf('_');
            if (firstUnderscoreIndex > 0) return fileNameWithoutExt.Substring(0, firstUnderscoreIndex).Trim();
            return fileNameWithoutExt.Trim();
        }

        public string GetNewRenamedPath(string originalPath, string newSubfolderName, string targetRootPath)
        {
            string baseName = GetBaseNameWithoutOldSuffix(Path.GetFileName(originalPath));
            string extension = Path.GetExtension(originalPath);
            string newFileName = $"{baseName}_{newSubfolderName}{extension}";
            string fullDestPath = Path.Combine(targetRootPath, newSubfolderName, newFileName);
            return GetUniqueFilePath(fullDestPath);
        }

        public void SaveSubFolderRules(List<SubFolderRule> rules)
        {
            try
            {
                _allSubFolderRules = rules; // Оновлюємо в пам'яті
                string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SubFolderRules.json");
                string json = JsonConvert.SerializeObject(rules, Formatting.Indented);
                File.WriteAllText(jsonPath, json);
                Log("✅ Правила підпапок оновлено та збережено.");
            }
            catch (Exception ex)
            {
                Log($"❌ Помилка збереження SubFolderRules: {ex.Message}");
            }
        }


        public void SaveOrganizationRules(List<OrganizationRule> rules)
        {
            try
            {
                _allOrganizationRules = rules; // Оновлюємо в пам'яті
                string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OrganizationRules.json");
                string json = JsonConvert.SerializeObject(rules, Formatting.Indented);
                File.WriteAllText(jsonPath, json);
                Log("✅ Правила організацій оновлено та збережено.");
            }
            catch (Exception ex)
            {
                Log($"❌ Помилка збереження OrganizationRules: {ex.Message}");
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


    }

    // --- КЛАСИ ДЛЯ КОНФІГУРАЦІЇ ---

    public class SubFolderRule
    {
        public string FolderName { get; set; }
        public List<string> ContentKeywords { get; set; }
    }

    public class OrganizationRule
    {
        public string Name { get; set; }
        public List<string> Keywords { get; set; }
    }
}