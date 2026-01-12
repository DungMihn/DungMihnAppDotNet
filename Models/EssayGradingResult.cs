namespace ExamSystem.Models
{
    public class EssayGradingResult
    {
        public int Score { get; set; }
        public int MaxScore { get; set; }
        public string Feedback { get; set; } = "";
        public bool Success { get; set; } = true;     
        public string ErrorMessage { get; set; } = ""; 
    }
}
