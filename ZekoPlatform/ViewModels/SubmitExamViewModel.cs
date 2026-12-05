namespace ZekoPlatform.ViewModels
{
    public class SubmitExamViewModel
    {
        public int AttemptId { get; set; }

        public List<StudentAnswerInputViewModel> Answers { get; set; } = new();
    }

    public class StudentAnswerInputViewModel
    {
        public int QuestionId { get; set; }

        public int? ChoiceId { get; set; }
    }
}
