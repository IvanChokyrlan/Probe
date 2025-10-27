using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Word = Microsoft.Office.Interop.Word;



// -----------------------------------------------------------------
// МОДЕЛЬ ДАНИХ КОНФІГУРАЦІЇ
// -----------------------------------------------------------------

// Клас, що представляє загальну структуру JSON
public class FullConfiguration
{
    public List<OrganizationRule> OrganizationRules { get; set; }
    public List<SubFolderRule> SubFolderRuleSets { get; set; }
}

// Правило для ідентифікації організації (Крок 1)
public class OrganizationRule
{
    public string Name { get; set; }
    public List<string> OrganizationKeywords { get; set; }
}

// Правило для ідентифікації підпапки/типу документа (Крок 2)
public class SubFolderRule
{
    public string FolderName { get; set; }
    public List<string> ContentKeywords { get; set; }
}

// -----------------------------------------------------------------
// КЛАС ОБРОБНИКА ФАЙЛІВ (FileProcessor.cs)
// -----------------------------------------------------------------
public class FileProcessor
{
    private List<OrganizationRule> _organizationRules;
    private List<SubFolderRule> _allSubFolderRules;
    private const string UNRECOGNIZED_ORG_NAME = "Невідома_Організація";
    private const string OTHER_FOLDER = "Інше";

    public FileProcessor()
    {
        LoadConfiguration();
    }

    // ------------------------- КОНФІГУРАЦІЯ -------------------------

    private void LoadConfiguration()
    {
        try
        {
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");
            if (!File.Exists(configPath))
            {
                _organizationRules = new List<OrganizationRule>();
                _allSubFolderRules = new List<SubFolderRule>();
                return;
            }

            string json = File.ReadAllText(configPath);
            var config = JsonConvert.DeserializeObject<FullConfiguration>(json);

            _organizationRules = config.OrganizationRules ?? new List<OrganizationRule>();
            _allSubFolderRules = config.SubFolderRuleSets ?? new List<SubFolderRule>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка завантаження конфігурації: {ex.Message}");
        }
    }

    // ------------------------- ЧИТАННЯ ВМІСТУ .DOC -------------------------

    private string ReadDocFile(string filePath)
    {
        Word.Application wordApp = null;
        Word.Document doc = null;
        string text = string.Empty;
        object missing = System.Reflection.Missing.Value;

        try
        {
            wordApp = new Word.Application();
            wordApp.Visible = false;

            object file = filePath;

            doc = wordApp.Documents.Open(
              ref file,          // 1. FileName
                      ref missing,       // 2. ConfirmConversions
                      ref missing,       // 3. ReadOnly
                      ref missing,       // 4. AddToRecentFiles
                      ref missing,       // 5. PasswordDocument
                      ref missing,       // 6. PasswordTemplate
                      ref missing,       // 7. Revert
                      ref missing,       // 8. WritePassword
                      ref missing,       // 9. WritePasswordTemplate
                      ref missing,       // 10. Format
                      ref missing,       // 11. Encoding
                      ref missing,       // 12. Visible
                      ref missing,       // 13. OpenAndRepair
                      ref missing,       // 14. DocumentDirection
                      ref missing,       // 15. NoEncodingDialog
                      ref missing        // 16. XMLTransform
                  );

            text = doc.Content.Text;
        }
        catch
        {
            return string.Empty;
        }
        finally
        {
            if (doc != null)
            {
                doc.Close(ref missing, ref missing, ref missing);
                System.Runtime.InteropServices.Marshal.ReleaseComObject(doc);
            }
            if (wordApp != null)
            {
                wordApp.Quit(ref missing, ref missing, ref missing);
                System.Runtime.InteropServices.Marshal.ReleaseComObject(wordApp);
            }
            doc = null;
            wordApp = null;
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        return text.Replace("\r", " ").Replace("\n", " ").Trim();
    }

    // ------------------------- ЧИТАННЯ ВМІСТУ ФАЙЛІВ (ОНОВЛЕНО) -------------------------

    public string GetFileTextContent(string filePath)
    {
        string extension = Path.GetExtension(filePath).ToLower();
        string text = string.Empty;

        try
        {
            if (extension == ".docx")
            {
                using (WordprocessingDocument wordDocument = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Open(filePath, false))
                {
                    text = wordDocument.MainDocumentPart.Document.Body.InnerText;
                }
            }
            else if (extension == ".doc")
            {
                text = ReadDocFile(filePath);
            }
            else if (extension == ".xlsx")
            {
                using (var package = new ExcelPackage(new FileInfo(filePath)))
                {
                    foreach (var worksheet in package.Workbook.Worksheets)
                    {
                        if (worksheet.Dimension != null)
                        {
                            text += string.Join(" ", worksheet.Cells.Select(c => c.Text ?? string.Empty).Where(t => !string.IsNullOrEmpty(t)));
                        }
                    }
                }
            }
            else if (extension == ".txt")
            {
                text = File.ReadAllText(filePath, Encoding.UTF8);
            }
        }
        catch (Exception)
        {
            return string.Empty;
        }

        // Нормалізація тексту
        text = Regex.Replace(text, @"\s+", " ").Trim().ToLower();
        return text;
    }

    // ------------------------- ЛОГІКА СОРТУВАННЯ -------------------------

    public OrganizationRule GetOrganizationByContent(string tempPath)
    {
        var filesToAnalyze = Directory.GetFiles(tempPath, "*.*", SearchOption.TopDirectoryOnly)
          .Where(f => f.EndsWith(".txt") || f.EndsWith(".docx") || f.EndsWith(".doc") || f.EndsWith(".xlsx"))
          .Take(5);

        foreach (string filePath in filesToAnalyze)
        {
            string content = GetFileTextContent(filePath);
            if (string.IsNullOrWhiteSpace(content)) continue;

            foreach (var rule in _organizationRules)
            {
                if (rule.OrganizationKeywords.Any(k => content.Contains(k.Trim().ToLower())))
                {
                    return rule;
                }
            }
        }
        return null;
    }

    /// <summary>
    /// Визначає правило підпапки (типу документа) на основі вмісту файлу, 
    /// вимагаючи мінімум 2 збіги повних слів (система балів).
    /// </summary>
    public SubFolderRule GetSubFolderByContent(string content)
    {
        if (string.IsNullOrWhiteSpace(content)) return null;

        const int MIN_SCORE_THRESHOLD = 2;

        if (_allSubFolderRules != null)
        {
            foreach (var subRule in _allSubFolderRules)
            {
                int currentScore = 0;

                foreach (string keyword in subRule.ContentKeywords)
                {
                    string normalizedKeyword = keyword.Trim().ToLower();

                    // Regex для пошуку ПОВНОГО СЛОВА
                    string pattern = @"\b" + Regex.Escape(normalizedKeyword) + @"\b";

                    // Рахуємо кількість входжень
                    currentScore += Regex.Matches(content, pattern).Count;
                }

                if (currentScore >= MIN_SCORE_THRESHOLD)
                {
                    return subRule;
                }
            }
        }
        return null;
    }

    // ------------------------- ДОПОМІЖНІ МЕТОДИ -------------------------

    public string GetUniqueFilePath(string filePath)
    {
        string dir = Path.GetDirectoryName(filePath);
        string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filePath);
        string extension = Path.GetExtension(filePath);
        int count = 1;

        string newPath = filePath;

        while (File.Exists(newPath) || Directory.Exists(newPath))
        {
            string newFileName = $"{fileNameWithoutExtension}({count}){extension}";
            newPath = Path.Combine(dir, newFileName);
            count++;
        }
        return newPath;
    }
}