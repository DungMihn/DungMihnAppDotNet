using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ExamSystem.Models;
using ExamSystem.Services;

namespace ExamSystem.Models.Questions
{
    /// <summary>
    /// Câu tự luận:
    /// - yêu cầu tối thiểu 100 từ
    /// - chấm bằng AI (Gemini) thông qua IGeminiGradingService
    /// </summary>
    public class EssayQuestion : Question
    {
        public int MinWords { get; set; } = 100;

        // Gợi ý các ý chính cần có (để đưa vào prompt hoặc hiển thị)
        public string ExpectedKeyPoints { get; set; } = "";

        public EssayQuestion(int id, string content, int points, string difficulty, int minWords = 100, string expectedKeyPoints = "")
        {
            Id = id;
            Content = content;
            Points = points;
            Difficulty = difficulty;
            MinWords = minWords;
            ExpectedKeyPoints = expectedKeyPoints;
        }

        public override string GetQuestionType() => "Essay (AI Grading)";

        public override void Display()
        {
            Console.WriteLine($"[{GetQuestionType()}] - {Points} điểm - {Difficulty}");
            Console.WriteLine($"{Id}. {Content}");
            Console.WriteLine($"(Viết tối thiểu {MinWords} từ. Kết thúc bằng dòng: END)");
            if (!string.IsNullOrWhiteSpace(ExpectedKeyPoints))
            {
                Console.WriteLine($"Gợi ý ý chính: {ExpectedKeyPoints}");
            }
        }

        /// <summary>
        /// Với Essay, CheckAnswer chỉ kiểm tra hợp lệ tối thiểu (>= MinWords).
        /// Chấm điểm thật dùng GradeWithAIAsync().
        /// </summary>
        public override bool CheckAnswer(string userAnswer)
        {
            int words = CountWords(userAnswer);
            return words >= MinWords;
        }

        public override void ShowCorrectAnswer()
        {
            Console.WriteLine("Câu tự luận: Không có đáp án cố định. Chấm theo tiêu chí nội dung/ý chính/cấu trúc/ngôn ngữ.");
            if (!string.IsNullOrWhiteSpace(ExpectedKeyPoints))
            {
                Console.WriteLine($"Các ý chính nên có: {ExpectedKeyPoints}");
            }
        }

        public async Task<EssayGradingResult> GradeWithAIAsync(string userAnswer, IGeminiGradingService gradingService)
        {
            // Nếu bài không đủ từ -> 0 điểm luôn
            if (!CheckAnswer(userAnswer))
            {
                return new EssayGradingResult
                {
                    Score = 0,
                    MaxScore = Points,
                    Success = true,
                    Feedback = $"Bài quá ngắn. Yêu cầu tối thiểu {MinWords} từ."
                };
            }

            try
            {
                var res = await gradingService.GradeEssayAsync(Content + PromptExtra(), userAnswer, Points);
                res.MaxScore = Points;
                return res;
            }
            catch (Exception ex)
            {
                // Xử lý lỗi API fail theo yêu cầu đề
                return new EssayGradingResult
                {
                    Score = 0,
                    MaxScore = Points,
                    Success = false,
                    ErrorMessage = ex.Message,
                    Feedback = "Không chấm được do lỗi AI. Vui lòng thử lại."
                };
            }
        }

        private string PromptExtra()
        {
            if (string.IsNullOrWhiteSpace(ExpectedKeyPoints)) return "";
            return $"\n\nCác ý chính cần có: {ExpectedKeyPoints}";
        }

        private int CountWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0;
            return Regex.Matches(text.Trim(), @"\S+").Count;
        }
    }
}
