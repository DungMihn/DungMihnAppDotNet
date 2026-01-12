using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExamSystem.Models.Questions;
using ExamSystem.Services;

namespace ExamSystem.Models
{
    public class Exam
    {

        public string Title { get; set; }
        public string Subject { get; set; }
        public int Duration { get; set; } // phút
        public DateTime StartTime { get; private set; }
        public List<Question> Questions { get; set; } = new List<Question>();
        public int PassingScore { get; set; } // %

        private readonly Dictionary<int, string> _answers = new Dictionary<int, string>();

        public Exam(string title, string subject, int duration, int passingScore)
        {
            Title = title;
            Subject = subject;
            Duration = duration;
            PassingScore = passingScore;
        }

        public void AddQuestion(Question q)
        {
            if (q == null) return;
            Questions.Add(q);
        }

        public void RemoveQuestion(int questionId)
        {
            var found = Questions.FirstOrDefault(x => x.Id == questionId);
            if (found != null) Questions.Remove(found);
        }

        public int CalculateTotalScore()
        {
            return Questions.Sum(q => q.Points);
        }

        public void ShuffleQuestions(int? seed = null)
        {
            var rng = seed.HasValue ? new Random(seed.Value) : new Random();
            ShuffleListInPlace(Questions, rng);
        }

        public void ShuffleAll(int? seed = null)
        {
            var rng = seed.HasValue ? new Random(seed.Value) : new Random();

            ShuffleListInPlace(Questions, rng);

            foreach (var q in Questions)
            {
                if (q is MultipleChoiceQuestion mcq)
                {
                    mcq.ShuffleOptions(rng.Next()); 
                }
            }
        }

        private static void ShuffleListInPlace<T>(IList<T> list, Random rng)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        public void Start(TimerService timer)
        {
            StartTime = DateTime.Now;
            _answers.Clear();

            timer.Start();

            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║             ONLINE EXAM MANAGEMENT SYSTEM               ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine($"Tiêu đề: {Title}");
            Console.WriteLine($"Môn: {Subject}");
            Console.WriteLine($"Thời gian: {Duration} phút");
            Console.WriteLine($"Số câu: {Questions.Count}");
            Console.WriteLine($"Điểm đạt: {PassingScore}%");
            Console.WriteLine(new string('─', 58));

            for (int i = 0; i < Questions.Count; i++)
            {
                if (timer.IsExpired)
                {
                    Console.WriteLine("\n⏰ HẾT GIỜ! Hệ thống sẽ tự động nộp bài.");
                    break;
                }

                var warn = timer.GetWarningMessage();
                if (!string.IsNullOrWhiteSpace(warn))
                {
                    Console.WriteLine($"\n{warn}");
                }

                Console.WriteLine($"\n⏳ Thời gian còn lại: {timer.Remaining:mm\\:ss}");

                var q = Questions[i];

                Console.WriteLine();
                q.Display();
                Console.WriteLine();

                string userAnswer;

                if (q is EssayQuestion)
                {
                    Console.WriteLine("Nhập bài làm (gõ END để kết thúc). Nếu hết giờ sẽ tự dừng:");
                    userAnswer = ReadMultiLineUntilEND(timer);
                }
                else
                {
                    Console.Write("Nhập đáp án: ");
                    userAnswer = Console.ReadLine() ?? "";
                }

                _answers[q.Id] = userAnswer;

                Console.WriteLine("\nNhấn Enter để sang câu tiếp theo...");
                Console.ReadLine();
                Console.Clear();
            }
        }

        public async Task<ExamResult> SubmitAsync(string studentName, IGeminiGradingService? grader = null)
        {
            var endTime = DateTime.Now;
            var timeTaken = endTime - StartTime;

            int maxScore = CalculateTotalScore();
            int totalScore = 0;

            var result = new ExamResult
            {
                StudentName = studentName,
                MaxScore = maxScore,
                TimeTaken = timeTaken
            };

            foreach (var q in Questions)
            {
                string userAnswer = _answers.TryGetValue(q.Id, out var ans) ? ans : "";
                DateTime answeredAt = DateTime.Now;

                if (q is EssayQuestion essay)
                {
                    if (grader == null)
                    {
                        var qrNoAI = new QuestionResult
                        {
                            QuestionId = q.Id,
                            QuestionType = q.GetQuestionType(),
                            Difficulty = q.Difficulty,
                            QuestionContent = q.Content,

                            UserAnswer = userAnswer,
                            CorrectAnswer = "Essay (AI grading)",

                            MaxScore = q.Points,
                            Score = 0,
                            IsCorrect = false,
                            Feedback = "Chưa cấu hình AI Grading Service.",
                            AnsweredAt = answeredAt
                        };

                        result.QuestionResults.Add(qrNoAI);
                        continue;
                    }

                    var grade = await essay.GradeWithAIAsync(userAnswer, grader);

                    var qrEssay = new QuestionResult
                    {
                        QuestionId = q.Id,
                        QuestionType = q.GetQuestionType(),
                        Difficulty = q.Difficulty,
                        QuestionContent = q.Content,

                        UserAnswer = userAnswer,
                        CorrectAnswer = "Essay (AI grading)",

                        MaxScore = q.Points,
                        Score = grade.Score,
                        IsCorrect = grade.Score >= (int)Math.Ceiling(q.Points * 0.5),
                        Feedback = grade.Success ? grade.Feedback : $"AI lỗi: {grade.ErrorMessage}. {grade.Feedback}",
                        AnsweredAt = answeredAt
                    };

                    totalScore += qrEssay.Score;
                    result.QuestionResults.Add(qrEssay);
                    continue;
                }

                bool ok = q.CheckAnswer(userAnswer);
                int score = ok ? q.Points : 0;

                string correct = GetCorrectAnswerString(q);
                string explanation = GetExplanationIfAny(q);

                var qr = new QuestionResult
                {
                    QuestionId = q.Id,
                    QuestionType = q.GetQuestionType(),
                    Difficulty = q.Difficulty,
                    QuestionContent = q.Content,

                    UserAnswer = userAnswer,
                    CorrectAnswer = correct,

                    MaxScore = q.Points,
                    Score = score,
                    IsCorrect = ok,
                    Feedback = ok
                        ? "Đúng."
                        : string.IsNullOrWhiteSpace(explanation) ? "Sai." : $"Sai. Giải thích: {explanation}",

                    AnsweredAt = answeredAt
                };

                totalScore += qr.Score;
                result.QuestionResults.Add(qr);
            }

            result.TotalScore = totalScore;
            result.Percentage = maxScore == 0 ? 0 : (double)totalScore / maxScore * 100.0;
            result.IsPassed = result.Percentage >= PassingScore;

            return result;
        }

        private static string ReadMultiLineUntilEND(TimerService timer)
        {
            var sb = new StringBuilder();

            while (true)
            {
                if (timer.IsExpired)
                {
                    sb.AppendLine("\n[Auto-stopped: hết giờ]");
                    break;
                }

                string line = Console.ReadLine();

                if (line != null && line.Trim().Equals("END", StringComparison.OrdinalIgnoreCase))
                    break;

                sb.AppendLine(line);
            }

            return sb.ToString();
        }

        private static string GetCorrectAnswerString(Question q)
        {
            if (q is MultipleChoiceQuestion mcq)
            {
                var labels = mcq.CorrectOptions.OrderBy(c => c);
                return string.Join(",", labels);
            }

            if (q is TrueFalseQuestion tf)
            {
                return tf.CorrectAnswer ? "True (T)" : "False (F)";
            }

            if (q is ShortAnswerQuestion sa)
            {
                return string.Join(" | ", sa.AcceptedAnswers);
            }

            if (q is EssayQuestion)
            {
                return "Essay (AI grading)";
            }

            return "N/A";
        }

        private static string GetExplanationIfAny(Question q)
        {
            if (q is TrueFalseQuestion tf && !string.IsNullOrWhiteSpace(tf.Explanation))
                return tf.Explanation;

            return "";
        }
    }
}
