using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using ExamSystem.Models;

namespace ExamSystem.Persistence
{
    public class ResultStore
    {
        private readonly string _filePath;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            TypeInfoResolver = new DefaultJsonTypeInfoResolver()
        };

        public ResultStore(string filePath = "results.json")
        {
            _filePath = filePath;
        }

        public List<ExamResult> LoadAll()
        {
            if (!File.Exists(_filePath)) return new List<ExamResult>();

            var json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json)) return new List<ExamResult>();

            return JsonSerializer.Deserialize<List<ExamResult>>(json, JsonOptions) ?? new List<ExamResult>();
        }

        public void SaveAll(List<ExamResult> results)
        {
            var json = JsonSerializer.Serialize(results ?? new List<ExamResult>(), JsonOptions);
            File.WriteAllText(_filePath, json);
        }

        public void AddResult(ExamResult result)
        {
            var list = LoadAll();
            list.Add(result);
            SaveAll(list);
        }

        public List<ExamResult> GetByStudent(string studentName)
        {
            studentName = (studentName ?? "").Trim();
            var list = LoadAll();
            return list
                .Where(r => string.Equals(r.StudentName, studentName, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(r => r.Percentage)
                .ThenBy(r => r.TimeTaken)
                .ToList();
        }
    }
}
