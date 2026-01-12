using System.Text;
using ExamSystem.Models;
using ExamSystem.Models.Questions;
using ExamSystem.Services;
using ExamSystem.Persistence;
using ExamSystem.Bank;

namespace ConsoleApplication1
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var fileService = new ExamFileService();
            string examPath = "exam.json";

            var resultStore = new ResultStore("results.json");

            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== MULTI-USER EXAM SYSTEM =====");
                Console.WriteLine("1) Sinh viên làm bài");
                Console.WriteLine("2) Xem Leaderboard (Top 10)");
                Console.WriteLine("3) So sánh 2 sinh viên (Best attempt)");
                Console.WriteLine("4) Xem lịch sử theo tên sinh viên");
                Console.WriteLine("0) Thoát");
                Console.Write("Chọn: ");
                string menu = Console.ReadLine()?.Trim();

                if (menu == "0") break;

                if (menu == "1")
                {

                    Exam exam = ChooseExam(fileService, examPath);

                    Console.Clear();
                    Console.WriteLine("===== THÔNG TIN SINH VIÊN =====");
                    Console.Write("Nhập tên sinh viên: ");
                    string studentName = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(studentName))
                        studentName = "Unknown";

                    exam.ShuffleAll(); 
                    var timer = new TimerService(exam.Duration);
                    exam.Start(timer);

                    IGeminiGradingService grader = new FakeGeminiGradingService();
                    ExamResult result = await exam.SubmitAsync(studentName, grader);

                    resultStore.AddResult(result);

                    PrintResult(result);

                    Console.WriteLine("\nĐã lưu kết quả vào results.json");
                    Console.WriteLine("Nhấn Enter để quay lại Menu...");
                    Console.ReadLine();
                }
                else if (menu == "2")
                {

                    var all = resultStore.LoadAll();
                    Console.Clear();

                    if (all.Count == 0)
                    {
                        Console.WriteLine("Chưa có kết quả trong results.json.");
                        Console.WriteLine("Nhấn Enter...");
                        Console.ReadLine();
                        continue;
                    }

                    var top = ResultComparer.GetLeaderboard(all, top: 10);

                    Console.WriteLine("===== LEADER BOARD (Top10) =====");
                    Console.WriteLine($"Tổng lượt thi: {all.Count}");
                    Console.WriteLine("---------------------------------------------");
                    Console.WriteLine($"{"#",3} {"Sinh viên",-20} {"%",8} {"Điểm",-10} {"Time",-8} {"Pass",-5}");
                    Console.WriteLine("---------------------------------------------");

                    int rank = 1;
                    foreach (var r in top)
                    {
                        Console.WriteLine($"{rank,3} {r.StudentName,-20} {r.Percentage,8:0.##} {($"{r.TotalScore}/{r.MaxScore}"),-10} {FormatTime(r.TimeTaken),-8} {(r.IsPassed ? "Yes" : "No"),-5}");
                        rank++;
                    }

                    Console.WriteLine("\nNhấn Enter...");
                    Console.ReadLine();
                }
                else if (menu == "3")
                {

                    var all = resultStore.LoadAll();
                    Console.Clear();

                    if (all.Count < 2)
                    {
                        Console.WriteLine("Cần ít nhất 2 kết quả để so sánh.");
                        Console.WriteLine("Nhấn Enter...");
                        Console.ReadLine();
                        continue;
                    }

                    Console.Write("Nhập tên sinh viên A: ");
                    string aName = Console.ReadLine() ?? "";
                    Console.Write("Nhập tên sinh viên B: ");
                    string bName = Console.ReadLine() ?? "";

                    var aBest = resultStore.GetByStudent(aName).FirstOrDefault();
                    var bBest = resultStore.GetByStudent(bName).FirstOrDefault();

                    if (aBest == null || bBest == null)
                    {
                        Console.WriteLine("Không tìm thấy kết quả của 1 trong 2 sinh viên.");
                        Console.WriteLine("Nhấn Enter...");
                        Console.ReadLine();
                        continue;
                    }

                    Console.WriteLine();
                    Console.WriteLine(ResultComparer.CompareTwo(aBest, bBest));

                    Console.WriteLine("\n--- Best of A ---");
                    Console.WriteLine($"{aBest.StudentName}: {aBest.TotalScore}/{aBest.MaxScore} ({aBest.Percentage:0.##}%), Time: {FormatTime(aBest.TimeTaken)}, Pass: {(aBest.IsPassed ? "Yes" : "No")}");

                    Console.WriteLine("\n--- Best of B ---");
                    Console.WriteLine($"{bBest.StudentName}: {bBest.TotalScore}/{bBest.MaxScore} ({bBest.Percentage:0.##}%), Time: {FormatTime(bBest.TimeTaken)}, Pass: {(bBest.IsPassed ? "Yes" : "No")}");

                    Console.WriteLine("\nNhấn Enter...");
                    Console.ReadLine();
                }
                else if (menu == "4")
                {

                    Console.Clear();
                    Console.Write("Nhập tên sinh viên: ");
                    string name = Console.ReadLine() ?? "";

                    var list = resultStore.GetByStudent(name);

                    if (list.Count == 0)
                    {
                        Console.WriteLine("Không có kết quả nào.");
                        Console.WriteLine("Nhấn Enter...");
                        Console.ReadLine();
                        continue;
                    }

                    Console.WriteLine($"===== LỊCH SỬ KẾT QUẢ: {name} =====");
                    int i = 1;
                    foreach (var r in list)
                    {
                        Console.WriteLine($"{i}. {r.TotalScore}/{r.MaxScore} ({r.Percentage:0.##}%) - Time: {FormatTime(r.TimeTaken)} - Pass: {(r.IsPassed ? "Yes" : "No")}");
                        i++;
                    }

                    Console.WriteLine("\nNhấn Enter...");
                    Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("Chọn không hợp lệ. Nhấn Enter...");
                    Console.ReadLine();
                }
            }
        }

        private static Exam ChooseExam(ExamFileService fileService, string examPath)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== EXAM MENU =====");
                Console.WriteLine("1) Load đề thi từ exam.json");
                Console.WriteLine("2) Tạo đề thi mẫu cố định (10 câu) và Save ra exam.json");
                Console.WriteLine("3) Tạo đề thi NGẪU NHIÊN từ Question Bank (theo difficulty) và Save ra exam.json");
                Console.Write("Chọn (1/2/3): ");
                string choice = Console.ReadLine()?.Trim();

                Exam exam;

                if (choice == "1")
                {
                    exam = fileService.LoadFromJson(examPath);
                    Console.WriteLine("✅ Đã load đề thi từ exam.json");
                    Console.WriteLine("Nhấn Enter để tiếp tục...");
                    Console.ReadLine();
                    return exam;
                }
                else if (choice == "3")
                {
                    var bank = BuildSampleQuestionBank();

                    var bp = new ExamBlueprint
                    {
                        EasyMCQ = 1,
                        MediumMCQ = 1,
                        HardMCQ = 1,
                        TrueFalse = 2,
                        ShortAnswer = 3,
                        Essay = 2,

                        DefaultTfdifficulty = "Medium",
                        DefaultSadifficulty = "Easy",
                        DefaultEssaydifficulty = "Hard"
                    };

                    exam = bank.GenerateRandomExam(
                        title: "OOP Final Test (Random from Bank)",
                        subject: "Lập trình hướng đối tượng",
                        duration: 60,
                        passingScore: 70,
                        bp: bp,
                        shuffleAll: true
                    );

                    fileService.SaveToJson(exam, examPath);
                    Console.WriteLine("✅ Đã tạo đề NGẪU NHIÊN và save ra exam.json");
                    Console.WriteLine("Thứ tự ID câu hỏi trong đề: " + string.Join(", ", exam.Questions.Select(q => q.Id)));
                    Console.WriteLine("Nhấn Enter để tiếp tục...");
                    Console.ReadLine();
                    return exam;
                }
                else
                {
                    exam = BuildFixedExam();
                    fileService.SaveToJson(exam, examPath);
                    Console.WriteLine("✅ Đã tạo đề CỐ ĐỊNH và save ra exam.json");
                    Console.WriteLine("Nhấn Enter để tiếp tục...");
                    Console.ReadLine();
                    return exam;
                }
            }
        }

        private static void PrintResult(ExamResult result)
        {
            Console.Clear();
            Console.WriteLine("===== KẾT QUẢ BÀI THI =====");
            Console.WriteLine($"Sinh viên: {result.StudentName}");
            Console.WriteLine($"Điểm: {result.TotalScore}/{result.MaxScore}");
            Console.WriteLine($"Tỉ lệ: {result.Percentage:0.##}%");
            Console.WriteLine($"Kết quả: {(result.IsPassed ? "✅ ĐẠT" : "❌ KHÔNG ĐẠT")}");
            Console.WriteLine($"Thời gian làm: {FormatTime(result.TimeTaken)}");
            Console.WriteLine();

            Console.WriteLine("===== CHI TIẾT TỪNG CÂU =====");
            foreach (var qr in result.QuestionResults)
            {
                Console.WriteLine("----------------------------------");
                Console.WriteLine($"Câu {qr.QuestionId} - {qr.QuestionType} ({qr.Score}/{qr.MaxScore})");
                Console.WriteLine(qr.QuestionContent);
                Console.WriteLine($"Trả lời: {qr.UserAnswer}");
                Console.WriteLine($"Nhận xét: {qr.Feedback}");
            }
        }

        private static string FormatTime(TimeSpan t)
            => $"{(int)t.TotalMinutes:00}:{t.Seconds:00}";

        private static Exam BuildFixedExam()
        {
            var exam = new Exam(
                title: "OOP Final Test",
                subject: "Lập trình hướng đối tượng",
                duration: 60,
                passingScore: 70
            );

            exam.AddQuestion(new MultipleChoiceQuestion(1, "Từ khóa nào dùng để khai báo lớp trong C#?",
                new List<string> { "struct", "interface", "class", "enum" }, new[] { 'C' }, 5, "Easy"));

            exam.AddQuestion(new MultipleChoiceQuestion(2, "Những ngôn ngữ nào sau đây là hướng đối tượng?",
                new List<string> { "C", "Java", "Python", "Assembly", "C#", "HTML" }, new[] { 'B', 'C', 'E' }, 10, "Medium"));

            exam.AddQuestion(new MultipleChoiceQuestion(3, "Những đặc điểm nào sau đây thuộc về lập trình hướng đối tượng (OOP)?",
                new List<string> { "Encapsulation", "Compilation", "Inheritance", "Polymorphism", "Linking" }, new[] { 'A', 'C', 'D' }, 15, "Hard"));

            exam.AddQuestion(new TrueFalseQuestion(4, "Interface trong C# có thể chứa phương thức có phần thân (implementation).",
                true, 5, "Easy", "Từ C# 8.0, interface có thể có default implementation."));

            exam.AddQuestion(new TrueFalseQuestion(5, "Một lớp trong C# có thể kế thừa từ nhiều lớp cha.",
                false, 5, "Medium", "C# không hỗ trợ đa kế thừa lớp, chỉ hỗ trợ đa kế thừa interface."));

            exam.AddQuestion(new ShortAnswerQuestion(6, "Từ khóa nào dùng để khai báo hằng số trong C#?",
                new List<string> { "const" }, 5, "Easy", false));

            exam.AddQuestion(new ShortAnswerQuestion(7, "Từ khóa nào dùng để ngăn lớp khác kế thừa một lớp trong C#?",
                new List<string> { "sealed" }, 5, "Medium", false));

            exam.AddQuestion(new ShortAnswerQuestion(8, "Từ khóa nào dùng để kế thừa lớp trong C#?",
                new List<string> { ":" }, 5, "Hard", true));

            exam.AddQuestion(new EssayQuestion(9, "Hãy trình bày 4 tính chất của lập trình hướng đối tượng và cho ví dụ minh họa bằng C#.",
                20, "Hard", 100, "Abstraction, Encapsulation, Inheritance, Polymorphism"));

            exam.AddQuestion(new EssayQuestion(10, "So sánh abstract class và interface trong C#. Khi nào nên dùng mỗi loại?",
                20, "Hard", 120, "abstract class vs interface, multiple inheritance, default implementation"));

            return exam;
        }

        private static QuestionBank BuildSampleQuestionBank()
        {
            var bank = new QuestionBank();

            bank.Add(new MultipleChoiceQuestion(101, "Từ khóa nào dùng để khai báo lớp trong C#?",
                new List<string> { "struct", "interface", "class", "enum" }, new[] { 'C' }, 5, "Easy"));

            bank.Add(new MultipleChoiceQuestion(102, "Kiểu dữ liệu nào lưu số nguyên trong C#?",
                new List<string> { "string", "int", "bool", "double" }, new[] { 'B' }, 5, "Easy"));

            bank.Add(new MultipleChoiceQuestion(201, "Những ngôn ngữ nào sau đây là hướng đối tượng?",
                new List<string> { "C", "Java", "Python", "Assembly", "C#", "HTML" }, new[] { 'B', 'C', 'E' }, 10, "Medium"));

            bank.Add(new MultipleChoiceQuestion(202, "Access modifiers nào tồn tại trong C#?",
                new List<string> { "public", "private", "protected", "package" }, new[] { 'A', 'B', 'C' }, 10, "Medium"));

            bank.Add(new MultipleChoiceQuestion(301, "Những đặc điểm nào thuộc OOP?",
                new List<string> { "Encapsulation", "Compilation", "Inheritance", "Polymorphism" }, new[] { 'A', 'C', 'D' }, 15, "Hard"));

            bank.Add(new TrueFalseQuestion(401, "Một lớp trong C# có thể kế thừa từ nhiều lớp cha.",
                false, 5, "Medium", "C# không hỗ trợ đa kế thừa lớp, chỉ hỗ trợ đa kế thừa interface."));

            bank.Add(new TrueFalseQuestion(402, "Interface trong C# có thể có default implementation.",
                true, 5, "Medium", "Từ C# 8.0."));

            bank.Add(new ShortAnswerQuestion(501, "Từ khóa nào dùng để khai báo hằng số trong C#?",
                new List<string> { "const" }, 5, "Easy", false));

            bank.Add(new ShortAnswerQuestion(502, "Từ khóa nào dùng để tạo đối tượng trong C#?",
                new List<string> { "new" }, 5, "Easy", false));

            bank.Add(new ShortAnswerQuestion(503, "Từ khóa nào khai báo phương thức ảo (có thể override)?",
                new List<string> { "virtual" }, 5, "Easy", false));

            bank.Add(new EssayQuestion(601, "Hãy trình bày 4 tính chất OOP và ví dụ trong C#.",
                20, "Hard", 100, "Abstraction, Encapsulation, Inheritance, Polymorphism"));

            bank.Add(new EssayQuestion(602, "So sánh abstract class và interface trong C#.",
                20, "Hard", 120, "abstract vs interface, multiple inheritance, default implementation"));

            return bank;
        }
    }
}
