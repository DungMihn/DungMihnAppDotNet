using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using ExamSystem.Models;
using ExamSystem.Models.Questions;
using System.Text.Json.Serialization.Metadata;


namespace ExamSystem.Persistence
{
    public class ExamFileService
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            TypeInfoResolver = new DefaultJsonTypeInfoResolver()
        };

        public void SaveToJson(Exam exam, string filePath)
        {
            if (exam == null) throw new ArgumentNullException(nameof(exam));

            var dto = ToDto(exam);
            var json = JsonSerializer.Serialize(dto, JsonOptions);
            File.WriteAllText(filePath, json);
        }

        public Exam LoadFromJson(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Không tìm thấy file đề thi.", filePath);

            var json = File.ReadAllText(filePath);
            var dto = JsonSerializer.Deserialize<ExamDto>(json, JsonOptions)
                      ?? throw new InvalidOperationException("File JSON không hợp lệ hoặc rỗng.");

            return FromDto(dto);
        }

        private static ExamDto ToDto(Exam exam)
        {
            var dto = new ExamDto
            {
                Title = exam.Title,
                Subject = exam.Subject,
                Duration = exam.Duration,
                PassingScore = exam.PassingScore,
                Questions = exam.Questions.Select(ToQuestionDto).ToList()
            };

            return dto;
        }

        private static QuestionDto ToQuestionDto(Question q)
        {
            var baseDto = new QuestionDto
            {
                Id = q.Id,
                Content = q.Content,
                Points = q.Points,
                Difficulty = q.Difficulty
            };

            switch (q)
            {
                case MultipleChoiceQuestion mcq:
                    baseDto.Type = "MultipleChoice";
                    baseDto.Options = mcq.Options?.ToList() ?? new List<string>();
                    baseDto.CorrectOptions = mcq.CorrectOptions
                        ?.OrderBy(c => c)
                        .Select(c => c.ToString())
                        .ToList() ?? new List<string>();
                    break;

                case TrueFalseQuestion tf:
                    baseDto.Type = "TrueFalse";
                    baseDto.CorrectAnswerBool = tf.CorrectAnswer;
                    baseDto.Explanation = tf.Explanation;
                    break;

                case ShortAnswerQuestion sa:
                    baseDto.Type = "ShortAnswer";
                    baseDto.AcceptedAnswers = sa.AcceptedAnswers?.ToList() ?? new List<string>();
                    baseDto.CaseSensitive = sa.CaseSensitive;
                    break;

                case EssayQuestion es:
                    baseDto.Type = "Essay";
                    baseDto.MinWords = es.MinWords;
                    baseDto.ExpectedKeyPoints = es.ExpectedKeyPoints;
                    break;

                default:
                    throw new NotSupportedException($"Không hỗ trợ loại câu hỏi: {q.GetType().Name}");
            }

            return baseDto;
        }

        private static Exam FromDto(ExamDto dto)
        {
            var exam = new Exam(dto.Title, dto.Subject, dto.Duration, dto.PassingScore);

            foreach (var qdto in dto.Questions)
            {
                exam.AddQuestion(FromQuestionDto(qdto));
            }

            return exam;
        }

        private static Question FromQuestionDto(QuestionDto d)
        {
            if (string.IsNullOrWhiteSpace(d.Type))
                throw new InvalidOperationException($"Question {d.Id}: thiếu Type.");

            switch (d.Type.Trim())
            {
                case "MultipleChoice":
                    if (d.Options == null || d.Options.Count < 4 || d.Options.Count > 6)
                        throw new InvalidOperationException($"MCQ {d.Id}: Options phải 4-6 lựa chọn.");

                    var correctChars = (d.CorrectOptions ?? new List<string>())
                        .Select(s => string.IsNullOrWhiteSpace(s) ? '?' : char.ToUpperInvariant(s.Trim()[0]))
                        .ToArray();

                    return new MultipleChoiceQuestion(
                        id: d.Id,
                        content: d.Content,
                        options: d.Options,
                        correctOptions: correctChars,
                        points: d.Points,
                        difficulty: d.Difficulty
                    );

                case "TrueFalse":
                    if (d.CorrectAnswerBool == null)
                        throw new InvalidOperationException($"TrueFalse {d.Id}: thiếu CorrectAnswerBool.");

                    return new TrueFalseQuestion(
                        id: d.Id,
                        content: d.Content,
                        correctAnswer: d.CorrectAnswerBool.Value,
                        points: d.Points,
                        difficulty: d.Difficulty,
                        explanation: d.Explanation ?? ""
                    );

                case "ShortAnswer":
                    if (d.AcceptedAnswers == null || d.AcceptedAnswers.Count == 0)
                        throw new InvalidOperationException($"ShortAnswer {d.Id}: thiếu AcceptedAnswers.");

                    return new ShortAnswerQuestion(
                        id: d.Id,
                        content: d.Content,
                        acceptedAnswers: d.AcceptedAnswers,
                        points: d.Points,
                        difficulty: d.Difficulty,
                        caseSensitive: d.CaseSensitive ?? false
                    );

                case "Essay":
                    return new EssayQuestion(
                        id: d.Id,
                        content: d.Content,
                        points: d.Points,
                        difficulty: d.Difficulty,
                        minWords: d.MinWords ?? 0,
                        expectedKeyPoints: d.ExpectedKeyPoints ?? ""
                    );

                default:
                    throw new NotSupportedException($"Type không hỗ trợ: {d.Type}");
            }
        }
    }
}
