using System;
using System.Collections.Generic;

namespace ExamSystem.Models
{
    public class ExamResult
    {
        public string StudentName { get; set; } = "";
        public int TotalScore { get; set; }
        public int MaxScore { get; set; }
        public double Percentage { get; set; }
        public bool IsPassed { get; set; }
        public TimeSpan TimeTaken { get; set; }

        public List<QuestionResult> QuestionResults { get; set; } = new List<QuestionResult>();
    }
}
