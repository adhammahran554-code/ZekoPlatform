using System.ComponentModel.DataAnnotations;

namespace ZekoPlatform.Models
{
    public class Choices
    {
        public int Id { get; set; }

        [Required]
        public int QuestionId { get; set; }

        [Required]
        public string ChoiceText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }

        public Questions? Question { get; set; }
    }
}


