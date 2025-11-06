using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text;
using Newtonsoft.Json;
// using Aspose.Cells.Rendering; // ⬅️ ВИДАЛЕНО: Не використовується

namespace Proba
{
    // ... (Enums, Delegate - без змін) ...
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

    public class FileProcessor
    {
        public event LogEventHandler OnLogMessage;

        public const string OTHER_FOLDER = "Інше";
        private const string SettingsFileName = "sorter_settings.json";

        private List<SubFolderRule> _allSubFolderRules;
        private List<OrganizationRule> _allOrganizationRules;

        private bool _templatesLoaded = true;

        public void Log(string message)
        {
            OnLogMessage?.Invoke(message);
        }

        // ... (Конструктор, LoadLastInputPath, SaveLastInputPath, LoadConfiguration, LoadOrganizationRules, LoadTemplateSamples, GetOrganizationByContent, GetSubFolderByContent - залишаються без змін) ...

        public FileProcessor()
        {
            Log("Ініціалізація FileProcessor...");
            LoadConfiguration();
            LoadOrganizationRules();
            LoadTemplateSamples();
            Log("Ініціалізація FileProcessor завершена.");
        }

        public string LoadLastInputPath()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, SettingsFileName);
                if (File.Exists(path))
                {
                    var settings = JsonConvert.DeserializeObject<dynamic>(File.ReadAllText(path));
                    return settings?.LastInputPath?.ToString();
                }
            }
            catch (Exception ex)
            {
                Log($"❌ Помилка завантаження останнього шляху: {ex.Message}");
            }
            return null;
        }

        public void SaveLastInputPath(string path)
        {
            try
            {
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, SettingsFileName);
                var settings = new { LastInputPath = path };
                File.WriteAllText(filePath, JsonConvert.SerializeObject(settings, Formatting.Indented));
                Log($"✅ Останній шлях збережено: {path}");
            }
            catch (Exception ex)
            {
                Log($"❌ Помилка збереження останнього шляху: {ex.Message}");
            }
        }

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

                Log($"    Організація '{rule.Name}': Загальний бал = {currentScore}");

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
            if (!_templatesLoaded)
            {
                LoadTemplateSamples();
            }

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
                            Log($"    ✅ Тип визначено (Статичне Ключове слово): {subRule.FolderName} (Ключ: '{keyword}').");
                            return subRule;
                        }
                    }
                }
            }

            Log("    ❌ Тип не визначено. Буде використано 'Інше'.");
            return null;
        }


        // 💡 СПРОЩЕННЯ: Використовуємо File.ReadAllText для .txt
        public string GetFileTextContent(string filePath)
        {
            if (!File.Exists(filePath)) return string.Empty;

            string extension = Path.GetExtension(filePath).ToLowerInvariant();

            try
            {
                switch (extension)
                {
                    // A. MS Word & ODT (Текстові документи)
                    case ".docx":
                    case ".doc":
                    case ".odt":
                        var wordDoc = new Aspose.Words.Document(filePath);
                        return wordDoc.GetText();

                    // B. MS Excel & ODS (Табличні документи)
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

                    // C. Простий текст
                    case ".txt":
                        // Використовуємо стандартний метод, це надійніше
                        return File.ReadAllText(filePath, Encoding.Default); // Encoding.Default для сумісності з різними кодуваннями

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

        // ... (GetUniqueFilePath, GetSubFolderRules, GetBaseNameWithoutOldSuffix, GetNewRenamedPath та класи Rule - залишаються без змін) ...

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

            if (fileNameWithoutExt.StartsWith("+ "))
            {
                fileNameWithoutExt = fileNameWithoutExt.Substring(2);
            }

            int firstUnderscoreIndex = fileNameWithoutExt.IndexOf('_');

            if (firstUnderscoreIndex > 0)
            {
                return fileNameWithoutExt.Substring(0, firstUnderscoreIndex).Trim();
            }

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
    }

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