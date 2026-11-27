namespace Online_sınav_platformu.ViewModels
{
    public class SubmitExamModel
    {
        public int SessionId { get; set; }
        public int ExamId { get; set; }
        public Dictionary<int, string> Answers { get; set; } = new();
    }
}
