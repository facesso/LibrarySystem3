using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace LibrarySystem
{
    public static class DataService
    {
        private static readonly string textFilePath = "library_data.txt";
        private static readonly string jsonFilePath = "library_data.json"; // убраны лишние пробелы

        public class LibraryData
        {
            public List<Book> Books { get; set; } = new List<Book>();
            public List<Reader> Readers { get; set; } = new List<Reader>();
            public List<BookLoan> Loans { get; set; } = new List<BookLoan>();
            public List<BookReturn> Returns { get; set; } = new List<BookReturn>();
        }

        public static void SaveDataToText(LibraryData data)
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== Books ===");
            foreach (var book in data.Books)
                sb.AppendLine(book.GetBookInfo());
            sb.AppendLine("\n=== Readers ===");
            foreach (var reader in data.Readers)
                sb.AppendLine(reader.GetReaderInfo());
            sb.AppendLine("\n=== Loans ===");
            foreach (var loan in data.Loans)
                sb.AppendLine(loan.GetLoanInfo());
            sb.AppendLine("\n=== Returns ===");
            foreach (var ret in data.Returns)
                sb.AppendLine(ret.GetReturnInfo());
            File.WriteAllText(textFilePath, sb.ToString(), Encoding.UTF8);
        }

        public static void SaveDataToJson(LibraryData data)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(jsonFilePath, json, Encoding.UTF8);
        }

        public static LibraryData LoadDataFromJson()
        {
            if (!File.Exists(jsonFilePath))
                return new LibraryData();
            string json = File.ReadAllText(jsonFilePath, Encoding.UTF8);
            return JsonSerializer.Deserialize<LibraryData>(json) ?? new LibraryData();
        }
    }
}