using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ExamSystem.Models;

namespace ExamSystem.Services
{
    public class FakeGeminiGradingService : IGeminiGradingService
    {
        public Task<EssayGradingResult> GradeEssayAsync(string questionContent, string studentAnswer, int maxScore)
        {
            var result = new EssayGradingResult
            {
                MaxScore = maxScore,
                Success = true
            };

            int words = CountWords(studentAnswer);

            if (words < 100)
            {
                result.Score = 0;
                result.Feedback = $"Bài quá ngắn ({words} từ). Yêu cầu tối thiểu 100 từ.";
                return Task.FromResult(result);
            }

            double score = 0;

            var keywords = ExtractKeywords(questionContent);

            int hit = keywords.Count == 0 ? 0 :
                keywords.Count(k => studentAnswer.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);

            double hitRatio = keywords.Count == 0 ? 0 : (double)hit / keywords.Count;

            score += maxScore * 0.40 * Math.Min(1.0, hitRatio + 0.25);
            score += maxScore * 0.30 * Math.Min(1.0, hitRatio + 0.15);

            bool hasParagraph = studentAnswer.Contains("\n") || studentAnswer.Contains("\r");
            bool hasConnectors = Regex.IsMatch(studentAnswer, @"\b(vì|do đó|tuy nhiên|hơn nữa|kết luận|tóm lại)\b",
                RegexOptions.IgnoreCase);
            if (hasParagraph) score += maxScore * 0.10;
            if (hasConnectors) score += maxScore * 0.10;

            bool looksOk = studentAnswer.Length >= 300 && !Regex.IsMatch(studentAnswer, @"@@@|###|<script", RegexOptions.IgnoreCase);
            if (looksOk) score += maxScore * 0.10;

            int finalScore = (int)Math.Round(score);
            finalScore = Math.Max(0, Math.Min(maxScore, finalScore));

            result.Score = finalScore;
            result.Feedback =
                $"(Demo AI) Bài {words} từ. Keyword match: {hit}/{keywords.Count}. " +
                $"Nhận xét: Nên trình bày rõ mở bài - thân bài - kết luận, có ví dụ minh hoạ.";

            return Task.FromResult(result);
        }

        private int CountWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0;
            return Regex.Matches(text.Trim(), @"\S+").Count;
        }

        private System.Collections.Generic.List<string> ExtractKeywords(string question)
        {
            if (string.IsNullOrWhiteSpace(question))
                return new System.Collections.Generic.List<string>();

            var words = Regex.Matches(question, @"[A-Za-zÀ-ỹ0-9]+")
                .Select(m => m.Value)
                .Where(w => w.Length >= 4)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(8)
                .ToList();

            return words;
        }
    }
}
