using System;
using System.Collections.Generic;
using System.Linq;
using ExamSystem.Models;

namespace ExamSystem.Services
{
    public class StatisticsService
    {
        public void PrintStatistics(ExamResult result)
        {
            Console.WriteLine("===== STATISTICS (Single Exam) =====");

            var byType = result.QuestionResults
                .GroupBy(q => q.QuestionType)
                .Select(g => new
                {
                    Type = g.Key,
                    Total = g.Count(),
                    Correct = g.Count(x => x.IsCorrect),
                    Wrong = g.Count(x => !x.IsCorrect),
                    Score = g.Sum(x => x.Score),
                    Max = g.Sum(x => x.MaxScore)
                })
                .ToList();

            foreach (var t in byType)
            {
                double pct = t.Max == 0 ? 0 : (double)t.Score / t.Max * 100.0;
                Console.WriteLine($"- {t.Type}: Đúng {t.Correct}/{t.Total}, Sai {t.Wrong}/{t.Total}, Điểm {t.Score}/{t.Max} ({pct:0.##}%)");
            }

            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"Tổng điểm: {result.TotalScore}/{result.MaxScore} ({result.Percentage:0.##}%)");
            Console.WriteLine($"Kết quả: {(result.IsPassed ? "✅ ĐẠT" : "❌ KHÔNG ĐẠT")}");
            Console.WriteLine($"Thời gian làm: {result.TimeTaken}");
        }

        public void PrintStatisticsForMany(List<ExamResult> results)
        {
            if (results == null || results.Count == 0)
            {
                Console.WriteLine("Chưa có dữ liệu để thống kê.");
                return;
            }

            Console.WriteLine("===== STATISTICS (Many Results) =====");
            double passRate = results.Count == 0 ? 0 : (double)results.Count(r => r.IsPassed) / results.Count * 100.0;

            double avgPct = results.Average(r => r.Percentage);
            TimeSpan avgTime = TimeSpan.FromSeconds(results.Average(r => r.TimeTaken.TotalSeconds));

            Console.WriteLine($"Số lượt: {results.Count}");
            Console.WriteLine($"Pass rate: {passRate:0.##}%");
            Console.WriteLine($"Điểm % trung bình: {avgPct:0.##}%");
            Console.WriteLine($"Thời gian trung bình: {avgTime}");

            // Top 3
            var top = results.OrderByDescending(r => r.Percentage).Take(3).ToList();
            Console.WriteLine("Top 3 kết quả:");
            for (int i = 0; i < top.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {top[i].StudentName} - {top[i].Percentage:0.##}% ({top[i].TotalScore}/{top[i].MaxScore})");
            }
        }
    }
}
