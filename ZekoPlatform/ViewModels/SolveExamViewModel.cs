using System.ComponentModel.DataAnnotations;

namespace ZekoPlatform.ViewModels
{
    public class SolveExamViewModel
    {
        public int AttemptId { get; set; }
        public string ExamName { get; set; } = "";
        public string Grade { get; set; } = "";

        public int RemainingSeconds { get; set; }

        public bool IsSubmitted { get; set; }

        public int Degree { get; set; }
        public int TotalDegree { get; set; }

        public List<SolveQuestionViewModel> Questions { get; set; } = new();
    }

    public class SolveQuestionViewModel
    {
        public int Id { get; set; }
        public string QuestionText { get; set; } = "";

        public int Degree { get; set; }
        public int EarnedDegree { get; set; }

        public List<SolveChoiceViewModel> Choices { get; set; } = new();
    }

    public class SolveChoiceViewModel
    {
        public int Id { get; set; }
        public string ChoiceText { get; set; } = "";

        public bool IsCorrect { get; set; }
        public bool IsSelected { get; set; }
    }
}
