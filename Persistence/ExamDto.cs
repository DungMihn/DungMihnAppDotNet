using System;
using System.Collections.Generic;

namespace ExamSystem.Persistence
{
    public class ExamDto
    {
        public string Title { get; set; } = "";
        public string Subject { get; set; } = "";
        public int Duration { get; set; }
        public int PassingScore { get; set; }

        public List<QuestionDto> Questions { get; set; } = new();
    }

    public class QuestionDto
    {
        public string Type { get; set; } = "";

        public int Id { get; set; }
        public string Content { get; set; } = "";
        public int Points { get; set; }
        public string Difficulty { get; set; } = "";

        public List<string>? Options { get; set; }
        public List<string>? CorrectOptions { get; set; } 
        public bool? CorrectAnswerBool { get; set; }
        public string? Explanation { get; set; }

        public List<string>? AcceptedAnswers { get; set; }
        public bool? CaseSensitive { get; set; }

        public int? MinWords { get; set; }
        public string? ExpectedKeyPoints { get; set; }
    }
}
