using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


// Класи для десеріалізації JSON
public class RootConfig
{
    public string RootStoragePath { get; set; }
    public List<OrganizationRule> Organizations { get; set; }
}

public class OrganizationRule
{
    public string Name { get; set; }
    public List<string> OrganizationKeywords { get; set; }
    public List<SubFolderRule> SubFolderRules { get; set; }
}

public class SubFolderRule
{
    public string FolderName { get; set; }
    public List<string> ContentKeywords { get; set; }
}


public class FileProcessor
{
    private RootConfig _config;
    private const string UNRECOGNIZED_FOLDER = "Нерозпізнано";

    public FileProcessor()
    {
        
        LoadConfiguration();
    }

    private void LoadConfiguration()
    {
        try
        {
            string json = File.ReadAllText("config.json");
            _config = JsonConvert.DeserializeObject<RootConfig>(json);
        }
        catch (Exception ex)
        {
            throw new Exception($"Помилка завантаження конфігурації: {ex.Message}");
        }
    }

    // =================================================================
    // МЕТОДИ ВИЛУЧЕННЯ ТЕКСТУ
    // =================================================================

    private string GetFileTextContent(string filePath)
    {
        if (!File.Exists(filePath)) return string.Empty;

        string extension = Path.GetExtension(filePath).ToLower();

        try
        {
            if (extension == ".txt" || extension == ".csv")
            {
                return File.ReadAllText(filePath, Encoding.UTF8);
            }
            else if (extension == ".xlsx")
            {
                // Читання тексту з Excel (потрібен EPPlus)
                using (var package = new ExcelPackage(new FileInfo(filePath)))
                {
                    var sb = new StringBuilder();
                    foreach (var worksheet in package.Workbook.Worksheets)
                    {
                        var dimension = worksheet.Dimension;
                        if (dimension == null) continue;

                        for (int row = dimension.Start.Row; row <= dimension.End.Row; row++)
                        {
                            for (int col = dimension.Start.Column; col <= dimension.End.Column; col++)
                            {
                                sb.Append(worksheet.Cells[row, col].Text + " ");
                            }
                        }
                    }
                    return sb.ToString();
                }
            }
            // TODO: Додати логіку для .docx, .pdf, якщо потрібно (вимагає інших бібліотек)

            return string.Empty; // Непідтримуваний тип файлу
        }
        catch (Exception)
        {
            // Ігноруємо помилки читання (наприклад, файл захищений паролем)
            return string.Empty;
        }
    }

    // =================================================================
    // РЕКУРСИВНЕ РОЗПАКУВАННЯ
    // =================================================================

    // Переміщує архів до tempFolder та рекурсивно розпаковує його
    private void ExtractRecursively(string archivePath, string tempFolder)
    {
        string fileName = Path.GetFileName(archivePath);
        string tempArchivePath = Path.Combine(tempFolder, fileName);

        // Переміщуємо архів до тимчасової папки
        File.Move(archivePath, tempArchivePath);

        // Якщо це не ZIP, виходимо
        if (Path.GetExtension(tempArchivePath).ToLower() != ".zip")
        {
            // TODO: Додати логіку для .rar, .7z, якщо потрібно (вимагає зовнішніх DLL)
            return;
        }

        try
        {
            // Створюємо нову тимчасову підпапку для розпакованого вмісту
            string extractPath = Path.Combine(tempFolder, Path.GetFileNameWithoutExtension(fileName));
            Directory.CreateDirectory(extractPath);

            // Розпаковуємо
            ZipFile.ExtractToDirectory(tempArchivePath, extractPath);
            File.Delete(tempArchivePath); // Видаляємо архів після розпакування

            // Рекурсивно перевіряємо розпакований вміст на наявність нових архівів
            foreach (var innerArchive in Directory.GetFiles(extractPath, "*.*", SearchOption.AllDirectories)
                                                  .Where(f => Path.GetExtension(f).ToLower() == ".zip"))
            {
                // Переносимо внутрішній архів на верхній рівень тимчасової папки
                // та обробляємо його
                string tempInnerPath = Path.Combine(tempFolder, Path.GetFileName(innerArchive));
                File.Move(innerArchive, tempInnerPath);
                ExtractRecursively(tempInnerPath, tempFolder);
            }
            // Після обробки рекурсивно видаляємо підпапку
            if (Directory.Exists(extractPath))
                Directory.Delete(extractPath, true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка розпакування: {ex.Message}");
            // Залишаємо архів у тимчасовій папці для подальшого аналізу
        }
    }

    // =================================================================
    // ОСНОВНИЙ МЕТОД ОБРОБКИ
    // =================================================================

    public string ProcessIncomingFile(string incomingFilePath)
    {
        string tempFolder = Path.Combine(Path.GetTempPath(), "TeleSort_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        try
        {
            // 1. Декомпресія
            ExtractRecursively(incomingFilePath, tempFolder);

            // Отримуємо всі розпаковані файли, крім можливих залишків архівів
            var allFiles = Directory.GetFiles(tempFolder, "*", SearchOption.TopDirectoryOnly)
                                    .Where(f => Path.GetExtension(f).ToLower() != ".zip").ToList();

            if (!allFiles.Any())
            {
                return "Помилка: Не знайдено файлів після розпакування.";
            }

            // 2. Класифікація Організації (аналізуємо всі файли для надійності)
            OrganizationRule matchedOrg = null;

            foreach (var file in allFiles.OrderBy(f => new FileInfo(f).CreationTime))
            {
                string content = GetFileTextContent(file).ToLower();
                matchedOrg = _config.Organizations.FirstOrDefault(rule =>
                    rule.OrganizationKeywords.Any(k => content.Contains(k.ToLower())));

                if (matchedOrg != null) break; // Знайшли організацію
            }

            string organizationName = matchedOrg?.Name ?? UNRECOGNIZED_FOLDER;
            string baseOrgPath = Path.Combine(_config.RootStoragePath, organizationName);
            Directory.CreateDirectory(baseOrgPath);

            // 3. Сортування за Типом Документа та Переміщення
            foreach (string sourceFile in allFiles)
            {
                string fileName = Path.GetFileName(sourceFile);
                string finalSubFolder = "Інше"; // Папка за замовчуванням

                // Якщо організація визначена, застосовуємо правила підпапок
                if (matchedOrg != null)
                {
                    string content = GetFileTextContent(sourceFile).ToLower();

                    foreach (var subRule in matchedOrg.SubFolderRules)
                    {
                        if (subRule.ContentKeywords.Any(k => content.Contains(k.ToLower())))
                        {
                            finalSubFolder = subRule.FolderName;
                            break;
                        }
                    }
                }

                // Формуємо кінцевий шлях
                string destinationFolder = Path.Combine(baseOrgPath, finalSubFolder);
                Directory.CreateDirectory(destinationFolder);
                string destinationPath = Path.Combine(destinationFolder, fileName);

                // Переміщення
                File.Move(sourceFile, destinationPath);
            }

            return $"Успішно оброблено. Файли переміщено до: {baseOrgPath}";
        }
        catch (Exception ex)
        {
            return $"Критична помилка обробки: {ex.Message}";
        }
        finally
        {
            // Очищення
            if (Directory.Exists(tempFolder))
            {
                Directory.Delete(tempFolder, true);
            }
        }
    }
}