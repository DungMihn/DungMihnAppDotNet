using System;
using System.Collections.Generic;
using System.Linq;

namespace ExamSystem.Models
{
    public static class ResultComparer
    {
        public static List<ExamResult> GetLeaderboard(List<ExamResult> results, int top = 10)
        {
            return results
                .OrderByDescending(r => r.Percentage)
                .ThenBy(r => r.TimeTaken)
                .Take(top)
                .ToList();
        }

        public static string CompareTwo(ExamResult a, ExamResult b)
        {
            double diff = a.Percentage - b.Percentage;
            string who = diff == 0 ? "Bằng nhau" : (diff > 0 ? a.StudentName : b.StudentName);
            return $"So sánh: {a.StudentName} ({a.Percentage:0.##}%) vs {b.StudentName} ({b.Percentage:0.##}%). " +
                   $"Kết quả: {(diff == 0 ? "Hòa" : $"{who} cao hơn {Math.Abs(diff):0.##}%")}.";
        }
    }
}
