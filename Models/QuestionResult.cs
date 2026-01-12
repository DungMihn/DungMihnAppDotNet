namespace ExamSystem.Models
{
    public class QuestionResult
    {
        public int QuestionId { get; set; }
        public string QuestionType { get; set; } = "";
        public string Difficulty { get; set; } = "";
        public string QuestionContent { get; set; } = "";

        public string UserAnswer { get; set; } = "";
        public string CorrectAnswer { get; set; } = "";

        public int Score { get; set; }
        public int MaxScore { get; set; }

        public bool IsCorrect { get; set; }
        public string Feedback { get; set; } = ""; 
        public DateTime AnsweredAt { get; set; }

    }

}
