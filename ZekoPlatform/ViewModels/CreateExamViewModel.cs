using System.ComponentModel.DataAnnotations;

namespace ZekoPlatform.ViewModels
{
    public class CreateExamViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Grade { get; set; } = string.Empty;

        [Range(1, 100)]
        public int NumberOfQuestions { get; set; }

        public DateTime Start { get; set; }

        public DateTime End { get; set; }

        public List<CreateQuestionViewModel> Questions { get; set; } = new List<CreateQuestionViewModel>();
    }

    public class CreateQuestionViewModel
    {
        [Required]
        public string QuestionText { get; set; } = string.Empty;

        [Range(1, 100)]
        public int Degree { get; set; } = 1;

        public List<string> Choices { get; set; }
            = new List<string> { "", "", "", "" };

        [Range(0, 3)]
        public int CorrectChoiceIndex { get; set; }
    }
}

