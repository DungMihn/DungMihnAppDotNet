using System;
using System.Collections.Generic;
using System.Linq;
using ExamSystem.Models.Questions;
using ExamSystem.Models;

namespace ExamSystem.Bank
{
    public class QuestionBank
    {
        private readonly List<Question> _questions = new();

        public IReadOnlyList<Question> Questions => _questions;

        // =========================
        // CRUD
        // =========================
        public void Add(Question q)
        {
            if (q == null) return;

            // tránh trùng Id
            if (_questions.Any(x => x.Id == q.Id))
                throw new InvalidOperationException($"QuestionId {q.Id} đã tồn tại trong bank.");

            _questions.Add(q);
        }

        public bool Remove(int id)
        {
            var found = _questions.FirstOrDefault(x => x.Id == id);
            if (found == null) return false;
            _questions.Remove(found);
            return true;
        }

        public Question? GetById(int id) => _questions.FirstOrDefault(x => x.Id == id);

        public List<Question> SearchByKeyword(string keyword)
        {
            keyword = (keyword ?? "").Trim();
            if (keyword.Length == 0) return new List<Question>();

            return _questions
                .Where(q => q.Content != null &&
                            q.Content.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Question> Filter(string? type = null, string? difficulty = null)
        {
            IEnumerable<Question> query = _questions;

            if (!string.IsNullOrWhiteSpace(type))
            {
                query = query.Where(q => q.GetQuestionType().Contains(type, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(difficulty))
            {
                query = query.Where(q => string.Equals(q.Difficulty, difficulty, StringComparison.OrdinalIgnoreCase));
            }

            return query.ToList();
        }

        // =========================
        // Random Exam Generator
        // =========================
        public Exam GenerateRandomExam(
            string title,
            string subject,
            int duration,
            int passingScore,
            ExamBlueprint bp,
            bool shuffleAll = true,
            int? seed = null)
        {
            var rng = seed.HasValue ? new Random(seed.Value) : new Random();

            var exam = new Exam(title, subject, duration, passingScore);

            // 1) MCQ theo difficulty
            AddRandomBy(exam, rng, typeof(MultipleChoiceQuestion), "Easy", bp.EasyMCQ);
            AddRandomBy(exam, rng, typeof(MultipleChoiceQuestion), "Medium", bp.MediumMCQ);
            AddRandomBy(exam, rng, typeof(MultipleChoiceQuestion), "Hard", bp.HardMCQ);

            // 2) TF / SA / Essay theo tổng số (lấy default difficulty nếu bạn muốn)
            AddRandomBy(exam, rng, typeof(TrueFalseQuestion), bp.DefaultTfdifficulty, bp.TrueFalse);
            AddRandomBy(exam, rng, typeof(ShortAnswerQuestion), bp.DefaultSadifficulty, bp.ShortAnswer);
            AddRandomBy(exam, rng, typeof(EssayQuestion), bp.DefaultEssaydifficulty, bp.Essay);

            // 3) Shuffle đề
            if (shuffleAll)
            {
                exam.ShuffleAll(rng.Next());
            }

            return exam;
        }

        private void AddRandomBy(Exam exam, Random rng, Type questionType, string difficulty, int count)
        {
            if (count <= 0) return;

            // Những câu chưa được chọn vào exam
            var usedIds = exam.Questions.Select(q => q.Id).ToHashSet();

            var pool = _questions
                .Where(q => questionType.IsInstanceOfType(q))
                .Where(q => string.Equals(q.Difficulty, difficulty, StringComparison.OrdinalIgnoreCase))
                .Where(q => !usedIds.Contains(q.Id))
                .ToList();

            if (pool.Count < count)
            {
                throw new InvalidOperationException(
                    $"Không đủ câu {questionType.Name} difficulty={difficulty}. Cần {count}, hiện có {pool.Count}."
                );
            }

            // random lấy count phần tử không trùng
            for (int i = 0; i < count; i++)
            {
                int index = rng.Next(pool.Count);
                exam.AddQuestion(pool[index]);
                pool.RemoveAt(index);
            }
        }
    }
}
