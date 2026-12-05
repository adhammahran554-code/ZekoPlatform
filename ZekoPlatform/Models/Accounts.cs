using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ZekoPlatform.Models
{
    public class Accounts : IdentityUser
    {

        [Required(ErrorMessage = "Grade is required")]
        [RegularExpression(
            @"^(Middle three|Senior one|Senior two general|Senior two baccaloria|Senior three|Senior three statistics | Admin | Teacher)$",
            ErrorMessage = "Invalid grade")]
        public string Grade { get; set; }

        public string? name { get; set; }
    }
}
