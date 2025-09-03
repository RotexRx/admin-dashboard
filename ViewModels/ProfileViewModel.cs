using static System.Net.Mime.MediaTypeNames;

namespace AdminDashboard.ViewModels
{
    public class ProfileViewModel
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string? PhoneNumber { get; set; }
        public string? Skills { get; set; }
        public string? Description { get; set; }
        public string? Pronouns { get; set; }
        public string Email { get; set; }
        public string Image { get; set; } = "";


        public string Photo()
        {
            string Path = "";
            if (string.IsNullOrEmpty(Image))
            {
                Path = "/images/users/no.jpg";
            }
            else
            {
                Path = "/images/" + Image;
            }
            return Path;
        }

        public string FullName()
        {
            string FullName = "";
            if (string.IsNullOrEmpty(FirstName) && string.IsNullOrEmpty(LastName))
            {
                FullName = "بدون نام";
            }
            else
            {
                FullName = FirstName + " " + LastName;
            }
            return FullName;
        }
    }

}
