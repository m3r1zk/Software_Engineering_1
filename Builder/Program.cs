using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;

namespace Builder
{
    public class Article
    {
        public string Title { get; set; }
        public List<string> Authors { get; set; }
        public string Content { get; set; }
        public string Checksum { get; set; }
        public bool IsValidChecksum { get; set; }
    }

    public class ArticleBuilder
    {
        private Article _article;

        public ArticleBuilder()
        {
            _article = new Article();
        }

        public ArticleBuilder SetTitle(string title)
        {
            _article.Title = title.Trim();
            return this;
        }

        public ArticleBuilder SetAuthors(string authorsList)
        {
            var authorNames = new List<string>();
            foreach (var author in authorsList.Split(';'))
            {
                authorNames.Add(author.Trim());
            }
            _article.Authors = authorNames;
            return this;
        }

        public ArticleBuilder SetContent(string content)
        {
            _article.Content = content.Trim();
            return this;
        }

        public ArticleBuilder Checksum(string checksum)
        {
            _article.Checksum = checksum.Trim();
            return this;
        }

        public Article Build()
        {
            return _article;
        }
    }

    public class ArticleParser
    {
        public Article ParseFile(string filePath)
        {
            string[] fileLines = File.ReadAllLines(filePath, Encoding.UTF8);
            ArticleBuilder builder = new ArticleBuilder();

            int currentLN = 0;
            string contentBody = string.Empty;

            foreach (string line in fileLines)
            {
                currentLN++;
                if (currentLN == 1)
                {
                    builder.SetTitle(line);
                }
                else if (currentLN == 2)
                {
                    builder.SetAuthors(line);
                }
                else if (currentLN == fileLines.Length)
                {
                    builder.Checksum(line);
                    builder.SetContent(contentBody);
                }
                else
                {
                    contentBody = contentBody + line + "\n";
                }
            }

            return builder.Build();
        }
    }

    public static class ChecksumVerifier
    {
        public static bool Verify(Article article)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] contentBytes = Encoding.UTF8.GetBytes(article.Content);
                byte[] hashBytes = sha256.ComputeHash(contentBytes);
                string computedChecksum = BitConverter.ToString(hashBytes)
                            .Replace("-", "")
                            .ToLower();
                return computedChecksum == article.Checksum;
            }
        }
    }

    internal class JsonArticleConverter
    {
        static void Main(string[] args)
        {
            string solD = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\.."));
            string datD = Path.Combine(solD, "Data");

            string inputFile = Path.Combine(datD, "TXTFILE.txt");
            string outputFile = Path.Combine(datD, "JSONFILE.json");

            var parser = new ArticleParser();
            var article = parser.ParseFile(inputFile);
            article.IsValidChecksum = ChecksumVerifier.Verify(article);

            var jsonSettings = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            string jsonContent = JsonSerializer.Serialize(article, jsonSettings);

            File.WriteAllText(outputFile, jsonContent, Encoding.UTF8);

            Console.WriteLine("Исходный файл сохранён в формате JSON");
        }
    }
}