using System;
using System.Threading;

namespace ExamSystem.Services
{
    public class TimerService
    {

        public string? GetWarningMessage()
        {
            var remaining = Remaining;

            if (!_warn5Sent && remaining <= TimeSpan.FromMinutes(5) && remaining > TimeSpan.FromMinutes(1))
            {
                _warn5Sent = true;
                return "⚠️ Cảnh báo: Còn 5 phút!";
            }

            if (!_warn1Sent && remaining <= TimeSpan.FromMinutes(1) && remaining > TimeSpan.Zero)
            {
                _warn1Sent = true;
                return "⚠️ Cảnh báo: Còn 1 phút!";
            }

            return null;
        }

        public int DurationMinutes { get; }
        public DateTime StartTime { get; private set; }

        private bool _warn5Sent = false;
        private bool _warn1Sent = false;
        private Timer? _timer;

        public TimerService(int durationMinutes)
        {
            DurationMinutes = durationMinutes;
        }

        public void Start()
        {
            StartTime = DateTime.Now;

            _timer = new Timer(CheckTime, null, 0, 1000); // check mỗi giây
        }

        private void CheckTime(object? state)
        {
            var remaining = Remaining;

            if (!_warn5Sent && remaining <= TimeSpan.FromMinutes(5) && remaining > TimeSpan.FromMinutes(1))
            {
                _warn5Sent = true;
                PrintWarning("⚠️ Còn 5 phút!");
            }

            if (!_warn1Sent && remaining <= TimeSpan.FromMinutes(1) && remaining > TimeSpan.Zero)
            {
                _warn1Sent = true;
                PrintWarning("⚠️ Còn 1 phút!");
            }

            if (remaining <= TimeSpan.Zero)
            {
                PrintWarning("⏰ HẾT GIỜ!");
                _timer?.Dispose();
            }
        }

        private void PrintWarning(string message)
        {
            // Lưu vị trí con trỏ
            int left = Console.CursorLeft;
            int top = Console.CursorTop;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.SetCursorPosition(0, 0);
            Console.WriteLine(message.PadRight(Console.WindowWidth - 1));
            Console.ResetColor();

            // Trả con trỏ về chỗ cũ
            Console.SetCursorPosition(left, top);
        }

        public TimeSpan Elapsed => DateTime.Now - StartTime;

        public TimeSpan Remaining
        {
            get
            {
                var total = TimeSpan.FromMinutes(DurationMinutes);
                var remain = total - Elapsed;
                return remain < TimeSpan.Zero ? TimeSpan.Zero : remain;
            }
        }

        public bool IsExpired => Remaining <= TimeSpan.Zero;
    }

}
