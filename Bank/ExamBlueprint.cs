namespace ExamSystem.Bank
{
    public class ExamBlueprint
    {
        public int EasyMCQ { get; set; }
        public int MediumMCQ { get; set; }
        public int HardMCQ { get; set; }

        public int TrueFalse { get; set; }      // tổng TF (đề bạn là 2)
        public int ShortAnswer { get; set; }    // tổng SA (đề bạn là 3)
        public int Essay { get; set; }          // tổng Essay (đề bạn là 2)

        // (tuỳ chọn) giới hạn difficulty cho TF/SA/Essay nếu muốn
        public string DefaultTfdifficulty { get; set; } = "Medium";
        public string DefaultSadifficulty { get; set; } = "Easy";
        public string DefaultEssaydifficulty { get; set; } = "Hard";
    }
}
