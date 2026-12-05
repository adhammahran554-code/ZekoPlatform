using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace ZekoPlatform.ViewModels
{
    public class RegisterViewModel
    {
        public string username { get; set; }
        public string password { get; set; }
        public string name { get; set; }
        public string grade { get; set; }
    }
}
