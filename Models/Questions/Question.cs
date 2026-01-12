using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Models.Questions
{
    // Lớp trừu tượng Question (Abstract Class)
    public abstract class Question
    {
        // ===== Chung cho tất cả loại câu hỏi =====
        public int Id { get; set; }
        public string Content { get; set; }     // Nội dung câu hỏi
        public int Points { get; set; }         // Số điểm câu này
        public string Difficulty { get; set; }  // Easy / Medium / Hard

        // ===== Phương thức bắt buộc lớp con phải override =====
        public abstract void Display();                 // In nội dung câu hỏi
        public abstract bool CheckAnswer(string userAnswer); // Chấm điểm
        public abstract void ShowCorrectAnswer();       // Hiển thị đáp án đúng
        public abstract string GetQuestionType();       // Loại câu hỏi (MCQ/T/F/Short/Essay)
    }
}

