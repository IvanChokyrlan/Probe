using OfficeOpenXml;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Text.RegularExpressions; // Додано для нормалізації тексту

// =================================================================
// КЛАСИ КОНФІГУРАЦІЇ
// =================================================================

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

// =================================================================
// ОСНОВНИЙ ПРОЦЕСОР ФАЙЛІВ
// =================================================================

public class FileProcessor
{
    private List<OrganizationRule> _organizationRules;
    private const string UNRECOGNIZED_ORG_NAME = "Невідома_Організація";
    private const string OTHER_FOLDER = "Інше";

    public FileProcessor()
    {
        // Для EPPlus 4.5.3.8 код ліцензування не потрібен.
        LoadConfiguration();
    }

    private void LoadConfiguration()
    {
        try
        {
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");
            string json = File.ReadAllText(configPath);
            // Десеріалізація безпосередньо у список (відповідає структурі JSON)
            _organizationRules = JsonConvert.DeserializeObject<List<OrganizationRule>>(json);
        }
        catch (Exception ex)
        {
            throw new Exception($"Помилка завантаження конфігурації: {ex.Message}");
        }
    }

    // =================================================================
    // ДОПОМІЖНІ МЕТОДИ
    // =================================================================

    // Вилучає текстовий вміст, включаючи підтримку DOCX та нормалізацію
    private string GetFileTextContent(string filePath)
    {
        if (!File.Exists(filePath)) return string.Empty;

        string extension = Path.GetExtension(filePath).ToLower();
        var sb = new StringBuilder();

        try
        {
            if (extension == ".txt" || extension == ".csv")
            {
                sb.Append(File.ReadAllText(filePath, Encoding.UTF8));
            }
            else if (extension == ".xlsx")
            {
                // Логіка читання Excel
                using (var package = new ExcelPackage(new FileInfo(filePath)))
                {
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
                }
            }
            else if (extension == ".docx") // Підтримка DOCX
            {
                using (WordprocessingDocument wordDocument = WordprocessingDocument.Open(filePath, false))
                {
                    Body body = wordDocument.MainDocumentPart.Document.Body;
                    if (body != null)
                    {
                        foreach (var paragraph in body.Descendants<Paragraph>())
                        {
                            sb.AppendLine(paragraph.InnerText);
                        }
                    }
                }
            }

            // Якщо файл не підтримується, повернемо порожній рядок
            if (sb.Length == 0) return string.Empty;

            string rawContent = sb.ToString();

            // --- НОРМАЛІЗАЦІЯ ТЕКСТУ для надійного пошуку ---
            // Замінюємо всі послідовності пробілів/нових рядків на один пробіл
            string normalizedContent = Regex.Replace(rawContent, @"\s+", " ");

            // Переводимо в нижній регістр для пошуку
            return normalizedContent.ToLower();
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }

    // Рекурсивно розпаковує архіви у тимчасову папку
    private void ExtractRecursively(string archivePath, string tempFolder, bool isPreCheck = false)
    {
        string fileName = Path.GetFileName(archivePath);
        string tempArchivePath = Path.Combine(tempFolder, fileName);

        // --- ВИПРАВЛЕННЯ: Уникаємо File.Move під час попередньої перевірки ---
        if (!isPreCheck && archivePath != tempArchivePath)
        {
            // Якщо це фінальне розпакування, переміщуємо архів
            File.Move(archivePath, tempArchivePath);
        }
        else if (isPreCheck && archivePath != tempArchivePath)
        {
            // Якщо це попередня перевірка, архів повинен бути скопійований раніше
        }

        if (Path.GetExtension(tempArchivePath).ToLower() != ".zip")
        {
            return;
        }

        try
        {
            string extractPath = Path.Combine(tempFolder, Path.GetFileNameWithoutExtension(fileName) + "_Extracted");
            Directory.CreateDirectory(extractPath);

            ZipFile.ExtractToDirectory(tempArchivePath, extractPath);
            if (!isPreCheck)
                File.Delete(tempArchivePath); // Видаляємо архів лише після фінального розпакування

            // Рекурсивна перевірка та переміщення вмісту на верхній рівень
            // ... (цей блок залишається без змін) ...
            foreach (var innerArchive in Directory.GetFiles(extractPath, "*.*", SearchOption.AllDirectories)
                                                  .Where(f => Path.GetExtension(f).ToLower() == ".zip"))
            {
                string tempInnerPath = Path.Combine(tempFolder, Path.GetFileName(innerArchive));
                File.Move(innerArchive, tempInnerPath);
                ExtractRecursively(tempInnerPath, tempFolder, isPreCheck); // Рекурсивний виклик
            }

            // Переміщення розпакованих файлів на верхній рівень тимчасової папки
            foreach (string file in Directory.GetFiles(extractPath, "*.*", SearchOption.AllDirectories))
            {
                string dest = Path.Combine(tempFolder, Path.GetFileName(file));
                dest = GetUniqueFilePath(dest);
                File.Move(file, dest);
            }

            if (Directory.Exists(extractPath))
                Directory.Delete(extractPath, true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка розпакування: {ex.Message}");
        }
    }

    // Визначає унікальний шлях
    private string GetUniqueFilePath(string baseFilePath)
    {
        // ... (метод GetUniqueFilePath залишається без змін) ...
        string directory = Path.GetDirectoryName(baseFilePath);
        string fileNameWithoutExt = Path.GetFileNameWithoutExtension(baseFilePath);
        string extension = Path.GetExtension(baseFilePath);
        string newFilePath = baseFilePath;
        int count = 1;

        while (File.Exists(newFilePath))
        {
            string uniqueName = $"{fileNameWithoutExt}_{count:D2}{extension}";
            newFilePath = Path.Combine(directory, uniqueName);
            count++;
        }
        return newFilePath;
    }

    // Визначає організацію, аналізуючи вміст архіву
    private OrganizationRule GetOrganizationByArchiveContent(string incomingArchivePath)
    {
        string tempPreCheck = Path.Combine(Path.GetTempPath(), "PreCheck_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempPreCheck);

        // ВИПРАВЛЕННЯ: Використовуємо File.Copy, щоб не видалити оригінал
        string tempArchivePath = Path.Combine(tempPreCheck, Path.GetFileName(incomingArchivePath));
        File.Copy(incomingArchivePath, tempArchivePath);

        try
        {
            ExtractRecursively(tempArchivePath, tempPreCheck, isPreCheck: true); // Передаємо прапор перевірки

            var filesToAnalyze = Directory.GetFiles(tempPreCheck, "*", SearchOption.TopDirectoryOnly)
                                         .Where(f => Path.GetExtension(f).ToLower() != ".zip")
                                         .OrderBy(f => new FileInfo(f).CreationTime)
                                         .Take(3);

            foreach (string filePath in filesToAnalyze)
            {
                string content = GetFileTextContent(filePath).ToLower();

                foreach (var rule in _organizationRules)
                {
                    if (rule.OrganizationKeywords.Any(k => content.Contains(k.ToLower())))
                    {
                        return rule;
                    }
                }
            }
            return null;

        }
        catch (Exception)
        {
            return null;
        }
        finally
        {
            if (Directory.Exists(tempPreCheck))
                Directory.Delete(tempPreCheck, true);
        }
    }

    // =================================================================
    // ОСНОВНИЙ МЕТОД ОБРОБКИ
    // =================================================================

    public string ProcessIncomingFile(string incomingArchivePath, string targetFolder)
    {
        if (_organizationRules == null || !_organizationRules.Any()) return "Помилка: Немає правил сортування.";

        // 0. Створюємо тимчасову папку для розпакування
        string tempFolder = Path.Combine(Path.GetTempPath(), "TeleSort_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // 1. Визначення організації
        OrganizationRule matchedOrg = GetOrganizationByArchiveContent(incomingArchivePath);
        string organizationKeyword = matchedOrg?.OrganizationKeywords.FirstOrDefault() ?? UNRECOGNIZED_ORG_NAME;

        // 2. Переміщення та ПЕРЕЗАПИС самого архіву
        string archiveExtension = Path.GetExtension(incomingArchivePath);
        string newArchiveName = $"{organizationKeyword}_{Path.GetFileNameWithoutExtension(incomingArchivePath)}{archiveExtension}";
        string finalArchivePath = Path.Combine(targetFolder, newArchiveName);

        // ЛОГІКА ПЕРЕЗАПИСУ АРХІВУ
        if (File.Exists(finalArchivePath))
        {
            try
            {
                File.Delete(finalArchivePath);
            }
            catch (Exception ex)
            {
                return $"Помилка: Не вдалося видалити старий архів '{Path.GetFileName(finalArchivePath)}' для перезапису: {ex.Message}";
            }
        }

        // Переміщуємо вхідний архів до цільової папки
        File.Move(incomingArchivePath, finalArchivePath);

        // 3. Розпакування з фінального місця (використовуємо flag=false, оскільки це фінальне розпакування)
        try
        {
            ExtractRecursively(finalArchivePath, tempFolder, isPreCheck: false);
        }
        catch (Exception ex)
        {
            return $"Помилка розпакування архіву '{Path.GetFileName(finalArchivePath)}': {ex.Message}";
        }

        // 4. Сортування файлів та Фінальне Перейменування
        var allFiles = Directory.GetFiles(tempFolder, "*", SearchOption.TopDirectoryOnly)
                                .Where(f => Path.GetExtension(f).ToLower() != ".zip").ToList();

        if (!allFiles.Any())
        {
            // Видаляємо архів, якщо він порожній або містив лише інші архіви
            File.Delete(finalArchivePath);
            return $"Успішно оброблено. Архів '{Path.GetFileName(finalArchivePath)}' був порожнім і видалений.";
        }

        foreach (string sourceFile in allFiles)
        {
            string originalFileName = Path.GetFileName(sourceFile);
            string finalSubFolder = OTHER_FOLDER;

            try
            {
                // Визначення Типу Документа (SubFolder)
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

                // Формування кінцевого шляху
                string destinationFolder = Path.Combine(targetFolder, finalSubFolder);
                Directory.CreateDirectory(destinationFolder);

                // Формат перейменування: Тип_Документа_Назва_Організації_Оригінальна_Назва_XX.розширення
                string newFileNameWithoutExt = $"{finalSubFolder}_{organizationKeyword}_{Path.GetFileNameWithoutExtension(originalFileName)}";
                string newFileName = newFileNameWithoutExt + Path.GetExtension(originalFileName);

                string finalFilePath = Path.Combine(destinationFolder, newFileName);

                // Уникнення конфлікту імен для ФАЙЛІВ
                finalFilePath = GetUniqueFilePath(finalFilePath);

                File.Move(sourceFile, finalFilePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка обробки файлу '{originalFileName}': {ex.Message}");
            }
        }

        // 5. Очищення
        if (Directory.Exists(tempFolder))
            Directory.Delete(tempFolder, true);

        return $"Успішно оброблено. Архів: {Path.GetFileName(finalArchivePath)}. Файли сортовано до {targetFolder}";
    }
}