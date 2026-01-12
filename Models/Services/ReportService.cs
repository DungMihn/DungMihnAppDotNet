using System;
using System.IO;
using System.Linq;
using System.Text;
using ExamSystem.Models;

namespace ExamSystem.Services
{
    public class ReportService
    {
        public void ExportToTxt(ExamResult result, string filePath)
        {
            var sb = new StringBuilder();

            sb.AppendLine("===== ONLINE EXAM REPORT =====");
            sb.AppendLine($"Student: {result.StudentName}");
            sb.AppendLine($"Score: {result.TotalScore}/{result.MaxScore}");
            sb.AppendLine($"Percentage: {result.Percentage:0.##}%");
            sb.AppendLine($"Passed: {(result.IsPassed ? "YES" : "NO")}");
            sb.AppendLine($"Time Taken: {result.TimeTaken}");
            sb.AppendLine();

            sb.AppendLine("===== DETAILS =====");
            foreach (var q in result.QuestionResults)
            {
                sb.AppendLine("----------------------------------------");
                sb.AppendLine($"Q{q.QuestionId} - {q.QuestionType} ({q.Score}/{q.MaxScore})");
                sb.AppendLine(q.QuestionContent);
                sb.AppendLine($"Your Answer: {q.UserAnswer}");
                sb.AppendLine($"Correct Answer: {q.CorrectAnswer}");
                if (!string.IsNullOrWhiteSpace(q.Feedback))
                    sb.AppendLine($"Feedback: {q.Feedback}");
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public void ExportToCsv(ExamResult result, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("StudentName,TotalScore,MaxScore,Percentage,IsPassed,TimeTaken");
            sb.AppendLine($"{Escape(result.StudentName)},{result.TotalScore},{result.MaxScore},{result.Percentage:0.##},{result.IsPassed},{Escape(result.TimeTaken.ToString())}");
            sb.AppendLine();
            sb.AppendLine("QuestionId,QuestionType,Score,MaxScore,IsCorrect,UserAnswer,CorrectAnswer,Feedback");

            foreach (var q in result.QuestionResults)
            {
                sb.AppendLine(
                    $"{q.QuestionId}," +
                    $"{Escape(q.QuestionType)}," +
                    $"{q.Score}," +
                    $"{q.MaxScore}," +
                    $"{q.IsCorrect}," +
                    $"{Escape(q.UserAnswer)}," +
                    $"{Escape(q.CorrectAnswer)}," +
                    $"{Escape(q.Feedback)}"
                );
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        private string Escape(string? s)
        {
            s ??= "";
            s = s.Replace("\"", "\"\"");
            return $"\"{s}\"";
        }
    }
}
