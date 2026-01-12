using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ExamSystem.Models.Questions
{
    /// <summary>
    /// Câu hỏi trả lời ngắn:
    /// - Trả lời 1-5 từ (khuyến nghị)
    /// - Chấp nhận nhiều biến thể đáp án đúng
    /// - Mặc định không phân biệt hoa thường
    /// - Có thể bật chế độ yêu cầu chính xác (case-sensitive) nếu cần
    /// </summary>
    public class ShortAnswerQuestion : Question
    {
        /// <summary>
        /// Danh sách đáp án chấp nhận (có thể nhiều biến thể).
        /// Ví dụ: ["const", "readonly", "Const", "ReadOnly"]
        /// </summary>
        public List<string> AcceptedAnswers { get; set; } = new List<string>();

        /// <summary>
        /// Nếu true -> phân biệt hoa thường.
        /// Nếu false -> không phân biệt hoa thường (mặc định).
        /// </summary>
        public bool CaseSensitive { get; set; } = false;

        /// <summary>
        /// Nếu true -> chuẩn hoá khoảng trắng (nhiều space -> 1 space), trim.
        /// </summary>
        public bool NormalizeSpaces { get; set; } = true;

        public ShortAnswerQuestion(
            int id,
            string content,
            IEnumerable<string> acceptedAnswers,
            int points,
            string difficulty,
            bool caseSensitive = false,
            bool normalizeSpaces = true)
        {
            Id = id;
            Content = content;
            Points = points;
            Difficulty = difficulty;

            CaseSensitive = caseSensitive;
            NormalizeSpaces = normalizeSpaces;

            if (acceptedAnswers != null)
                AcceptedAnswers = acceptedAnswers.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
        }

        public override string GetQuestionType() => "Short Answer";

        public override void Display()
        {
            Console.WriteLine($"[{GetQuestionType()}] - {Points} điểm - {Difficulty}");
            Console.WriteLine($"{Id}. {Content}");
            Console.WriteLine("(Trả lời ngắn 1-5 từ)");
        }

        public override bool CheckAnswer(string userAnswer)
        {
            if (string.IsNullOrWhiteSpace(userAnswer))
                return false;

            string user = Normalize(userAnswer);

            foreach (var ans in AcceptedAnswers)
            {
                string correct = Normalize(ans);

                if (CaseSensitive)
                {
                    if (user == correct) return true;
                }
                else
                {
                    if (string.Equals(user, correct, StringComparison.OrdinalIgnoreCase)) return true;
                }
            }

            return false;
        }

        public override void ShowCorrectAnswer()
        {
            if (AcceptedAnswers == null || AcceptedAnswers.Count == 0)
            {
                Console.WriteLine("Chưa cấu hình đáp án.");
                return;
            }

            Console.WriteLine("Đáp án chấp nhận:");
            foreach (var a in AcceptedAnswers)
            {
                Console.WriteLine($"- {a}");
            }
        }

        private string Normalize(string input)
        {
            if (input == null) return "";

            string s = input.Trim();

            if (NormalizeSpaces)
            {
                // Chuẩn hoá nhiều khoảng trắng thành 1 khoảng trắng
                s = Regex.Replace(s, @"\s+", " ");
            }

            return s;
        }
    }
}
