using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text;
using Newtonsoft.Json;
using Aspose.Words;  // Для DOCX, DOC, ODT
using Aspose.Cells;  // Для XLSX, XLS, ODS
// Примітка: Припускається, що Aspose.Words та Aspose.Cells встановлені через NuGet.

namespace Proba
{
    // -----------------------------------------------------------------
    // ПЕРЕРАХУВАННЯ (ENUMS)
    // -----------------------------------------------------------------

    public enum FileOperationMode
    {
        None, // Не переміщати і не копіювати
        Copy, // Копіювати в цільову папку
        Move  // Перемістити в цільову папку (за замовчуванням)
    }

    public enum SortingMode
    {
        KeywordsOnly,   // Лише за статичними ключовими словами
    }

    // -----------------------------------------------------------------
    // ДЕЛЕГАТ ТА ПОДІЯ ДЛЯ ЛОГУВАННЯ
    // -----------------------------------------------------------------
    public delegate void LogEventHandler(string message);

    public class FileProcessor
    {
        public event LogEventHandler OnLogMessage;

        public const string OTHER_FOLDER = "Інше";
        private const string SettingsFileName = "sorter_settings.json";

        private List<SubFolderRule> _allSubFolderRules;
        private List<OrganizationRule> _allOrganizationRules;

        private bool _templatesLoaded = true;

        private void Log(string message)
        {
            if (OnLogMessage != null)
            {
                OnLogMessage.Invoke(message);
            }
        }

        public FileProcessor()
        {
            Log("Ініціалізація FileProcessor...");
            LoadConfiguration();
            LoadOrganizationRules();
            LoadTemplateSamples();
            Log("Ініціалізація FileProcessor завершена.");
        }

        // --- МЕТОДИ ЗБЕРЕЖЕННЯ/ЗАВАНТАЖЕННЯ ШЛЯХУ (Без змін) ---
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

        // --- МЕТОДИ ЗАВАНТАЖЕННЯ КОНФІГУРАЦІЇ (Без змін) ---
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

        // --- МЕТОД ШАБЛОНІВ (ЗАГЛУШКА) (Без змін) ---
        private void LoadTemplateSamples()
        {
            Log("ℹ️ Режим сортування: Використовуються лише статичні ключові слова. Завантаження шаблонів пропущено.");
            _templatesLoaded = true;
        }

        // --- ЛОГІКА РОЗПІЗНАВАННЯ ОРГАНІЗАЦІЇ (Без змін) ---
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

            // Читаємо ВСІ файли в корені TEMP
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


        // --- ЛОГІКА РОЗПІЗНАВАННЯ ПІДПАПКИ (Без змін) ---
        public SubFolderRule GetSubFolderByContent(string content, SortingMode mode)
        {
            if (!_templatesLoaded)
            {
                LoadTemplateSamples();
            }

            if (string.IsNullOrWhiteSpace(content)) return null;

            string normalizedContent = content.ToLower();

            // ЕТАП 1: ВИЗНАЧЕННЯ ЗА СТАТИЧНИМИ КЛЮЧОВИМИ СЛОВАМИ (KeywordsOnly)
            if (_allSubFolderRules != null)
            {
                foreach (var subRule in _allSubFolderRules)
                {
                    if (subRule.ContentKeywords == null) continue;

                    foreach (string keyword in subRule.ContentKeywords)
                    {
                        string normalizedKeyword = keyword.Trim().ToLower();
                        // Шукаємо слово цілком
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


        // --- МЕТОД ВИЛУЧЕННЯ ТЕКСТУ (З ПІДТРИМКОЮ ODS/ODT) (Без змін) ---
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
                        return File.ReadAllText(filePath, Encoding.UTF8);

                    default:
                        return string.Empty;
                }
            }
            catch (Exception ex)
            {
                Log($"❌ Помилка вилучення контенту з '{Path.GetFileName(filePath)}' ({extension}) за допомогою Aspose: {ex.Message}");
                return string.Empty;
            }
        }

        // --- МЕТОД ГЕНЕРАЦІЇ УНІКАЛЬНОГО ШЛЯХУ (Без змін) ---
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
            // Повертаємо копію списку, щоб уникнути зовнішніх змін оригінальних правил
            if (_allSubFolderRules == null)
            {
                // На випадок, якщо завантаження не вдалося, повертаємо порожній список.
                return new List<SubFolderRule>();
            }
            return new List<SubFolderRule>(_allSubFolderRules);
        }

        private string GetBaseNameWithoutOldSuffix(string fileName)
        {
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);

            // 1. Прибираємо префікс "+ "
            if (fileNameWithoutExt.StartsWith("+ "))
            {
                fileNameWithoutExt = fileNameWithoutExt.Substring(2);
            }

            // 2. Знаходимо перше підкреслення
            int firstUnderscoreIndex = fileNameWithoutExt.IndexOf('_');

            if (firstUnderscoreIndex > 0)
            {
                // Повертаємо лише частину до першого підкреслення (наприклад, '115 омбр')
                return fileNameWithoutExt.Substring(0, firstUnderscoreIndex).Trim();
            }

            // Якщо підкреслення немає, повертаємо очищене ім'я
            return fileNameWithoutExt.Trim();
        }

        public string GetNewRenamedPath(string originalPath, string newSubfolderName, string targetRootPath)
        {
            // 1. Отримуємо базове ім'я: '115 омбр'
            string baseName = GetBaseNameWithoutOldSuffix(Path.GetFileName(originalPath));

            string extension = Path.GetExtension(originalPath);

            // 2. Формуємо нове ім'я: '115 омбр_Супровід.docx'
            string newFileName = $"{baseName}_{newSubfolderName}{extension}";

            // 3. Формуємо повний шлях до цільової папки
            // Припускається, що finalDestFolder = Path.Combine(targetRootPath, newSubfolderName)
            string fullDestPath = Path.Combine(targetRootPath, newSubfolderName, newFileName);

            // 4. Забезпечуємо унікальність (на випадок, якщо такий файл вже є)
            // Наприклад: '115 омбр_Супровід (1).docx'
            return GetUniqueFilePath(fullDestPath);
        }
    }
    // Кінець FileProcessor

    // --- КЛАСИ ДЛЯ КОНФІГУРАЦІЇ (Без змін) ---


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