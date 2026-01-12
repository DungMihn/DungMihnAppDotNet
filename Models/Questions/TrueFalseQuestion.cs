using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Models.Questions
{
    public class TrueFalseQuestion : Question
    {
        public bool CorrectAnswer { get; set; }  // True = T ; False = F
        public string Explanation { get; set; }  // Giải thích (tuỳ chọn)

        public TrueFalseQuestion(int id, string content, bool correctAnswer, int points, string difficulty, string explanation = "")
        {
            Id = id;
            Content = content;
            CorrectAnswer = correctAnswer;
            Points = points;
            Difficulty = difficulty;
            Explanation = explanation;
        }

        // Hiển thị câu hỏi
        public override void Display()
        {
            Console.WriteLine($"[{GetQuestionType()}] - {Points} điểm - {Difficulty}");
            Console.WriteLine($"{Id}. {Content}");
            Console.WriteLine("A. True (T)");
            Console.WriteLine("B. False (F)");
        }

        // Kiểm tra đáp án
        public override bool CheckAnswer(string userAnswer)
        {
            userAnswer = userAnswer.Trim().ToLower();

            // Chấp nhận dạng: T, F, True, False
            bool userChoice;
            if (userAnswer == "t" || userAnswer == "true") userChoice = true;
            else if (userAnswer == "f" || userAnswer == "false") userChoice = false;
            else return false; // Nhập sai định dạng → tính sai luôn

            return userChoice == CorrectAnswer;
        }

        // Hiển thị đáp án đúng
        public override void ShowCorrectAnswer()
        {
            string answer = CorrectAnswer ? "True (T)" : "False (F)";
            Console.WriteLine($"Đáp án đúng: {answer}");

            if (!string.IsNullOrWhiteSpace(Explanation))
                Console.WriteLine($"Giải thích: {Explanation}");
        }

        public override string GetQuestionType() => "True/False";
    }
}

