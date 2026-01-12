using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ExamSystem.Models.Questions
{
    /// <summary>
    /// Câu hỏi trắc nghiệm nhiều đáp án đúng (A,B,C,D,E,F)
    /// - Sinh viên có thể trả lời: "A,C" hoặc "B,D,E"
    /// - Chỉ được điểm nếu chọn ĐÚNG TẤT CẢ đáp án đúng và KHÔNG chọn thừa
    /// </summary>
    public class MultipleChoiceQuestion : Question
    {
        /// <summary>
        /// Danh sách lựa chọn (A,B,C,D,E,F)
        /// Index 0 -> A, 1 -> B, ...
        /// </summary>
        public List<string> Options { get; set; } = new List<string>();

        /// <summary>
        /// Danh sách đáp án đúng theo chữ cái: 'A','C','E',...
        /// </summary>
        public HashSet<char> CorrectOptions { get; set; } = new HashSet<char>();

        public MultipleChoiceQuestion(
            int id,
            string content,
            List<string> options,
            IEnumerable<char> correctOptions,
            int points,
            string difficulty)
        {
            if (options == null || options.Count < 4 || options.Count > 6)
                throw new ArgumentException("MultipleChoiceQuestion phải có từ 4 đến 6 lựa chọn.");

            Id = id;
            Content = content;
            Options = options;
            Points = points;
            Difficulty = difficulty;

            // Chuẩn hóa đáp án đúng sang chữ in hoa
            CorrectOptions = new HashSet<char>(
                correctOptions.Select(c => char.ToUpperInvariant(c))
            );
        }

        public override string GetQuestionType() => "Multiple Choice (Multi-Answer)";

        public override void Display()
        {
            Console.WriteLine($"[{GetQuestionType()}] - {Points} điểm - {Difficulty}");
            Console.WriteLine($"{Id}. {Content}");

            // In các lựa chọn: A. xxx, B. yyy, ...
            for (int i = 0; i < Options.Count; i++)
            {
                char label = (char)('A' + i);
                Console.WriteLine($" {label}. {Options[i]}");
            }
        }

        public override bool CheckAnswer(string userAnswer)
        {
            if (string.IsNullOrWhiteSpace(userAnswer))
                return false;

            userAnswer = userAnswer.Trim().ToUpperInvariant();
            var userSet = new HashSet<char>();

            // Nếu có dấu phẩy / chấm phẩy → kiểu "B,C,E"
            if (userAnswer.Contains(',') || userAnswer.Contains(';'))
            {
                var parts = userAnswer
                    .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var p in parts)
                {
                    var trimmed = p.Trim();
                    if (trimmed.Length == 0) continue;

                    char c = trimmed[0];
                    userSet.Add(c);
                }
            }
            else
            {
                // Không có dấu phẩy → kiểu "BCE"
                foreach (char c in userAnswer)
                {
                    if (char.IsLetter(c))
                    {
                        userSet.Add(c);
                    }
                }
            }

            if (userSet.Count == 0)
                return false;

            // Kiểm tra có nằm trong khoảng A..(A + Options.Count - 1) không
            char maxLabel = (char)('A' + Options.Count - 1);
            foreach (var c in userSet)
            {
                if (c < 'A' || c > maxLabel)
                {
                    // nhập ngoài phạm vi → sai
                    return false;
                }
            }

            // Đúng khi chọn ĐỦ & KHÔNG THỪA
            return userSet.SetEquals(CorrectOptions);
        }


        public override void ShowCorrectAnswer()
        {
            if (CorrectOptions == null || CorrectOptions.Count == 0)
            {
                Console.WriteLine("Chưa cấu hình đáp án đúng.");
                return;
            }

            // Sắp xếp A,B,C,...
            var sorted = CorrectOptions.OrderBy(c => c).ToList();
            string labels = string.Join(",", sorted);

            Console.WriteLine($"Đáp án đúng: {labels}");

            // In kèm nội dung lựa chọn cho dễ hiểu
            Console.WriteLine("Chi tiết:");
            foreach (char c in sorted)
            {
                int index = c - 'A';
                if (index >= 0 && index < Options.Count)
                {
                    Console.WriteLine($" {c}. {Options[index]}");
                }
            }
        }
        public void ShuffleOptions(int? seed = null)
        {
            var rng = seed.HasValue ? new Random(seed.Value) : new Random();

            // Tạo list các cặp (OptionText, IsCorrect)
            var pairs = new List<(string Text, bool IsCorrect)>();
            for (int i = 0; i < Options.Count; i++)
            {
                char label = (char)('A' + i);
                bool isCorrect = CorrectOptions.Contains(label);
                pairs.Add((Options[i], isCorrect));
            }

            // Fisher–Yates shuffle pairs
            for (int i = pairs.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (pairs[i], pairs[j]) = (pairs[j], pairs[i]);
            }

            // Gán lại Options và CorrectOptions mới theo vị trí sau shuffle
            Options = pairs.Select(p => p.Text).ToList();

            CorrectOptions.Clear();
            for (int i = 0; i < pairs.Count; i++)
            {
                if (pairs[i].IsCorrect)
                {
                    CorrectOptions.Add((char)('A' + i));
                }
            }
        }

    }
}
