using System;
using ExamSystem.Models;

namespace ExamSystem.Services
{
    public class ReviewService
    {
        public void StartReview(ExamResult result)
        {
            Console.Clear();
            Console.WriteLine("===== REVIEW MODE =====");
            Console.WriteLine("Nhập số câu để xem chi tiết, hoặc 0 để thoát.");

            while (true)
            {
                Console.Write("\nChọn câu (0 để thoát): ");
                var input = Console.ReadLine();

                if (!int.TryParse(input, out int qid)) continue;
                if (qid == 0) break;

                var qr = result.QuestionResults.Find(x => x.QuestionId == qid);
                if (qr == null)
                {
                    Console.WriteLine("Không tìm thấy câu này.");
                    continue;
                }

                Console.WriteLine("\n----------------------------------------");
                Console.WriteLine($"Câu {qr.QuestionId} - {qr.QuestionType}");
                Console.WriteLine(qr.QuestionContent);
                Console.WriteLine($"Bạn trả lời: {qr.UserAnswer}");
                Console.WriteLine($"Đáp án đúng: {qr.CorrectAnswer}");
                Console.WriteLine($"Kết quả: {(qr.IsCorrect ? "✅ ĐÚNG" : "❌ SAI")} - Điểm: {qr.Score}/{qr.MaxScore}");
                if (!string.IsNullOrWhiteSpace(qr.Feedback))
                    Console.WriteLine($"Nhận xét: {qr.Feedback}");
            }
        }
    }
}
