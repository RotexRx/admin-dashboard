using Microsoft.AspNetCore.Identity;
namespace AdminDashboard.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } 

        public string LastName { get; set; } 
        public string Image { get; set; }
        public string? PhoneNumber{ get; set; }

        public string? Skills { get; set; }

        public string? Description { get; set; }

        public string? Pronouns { get; set; }

        public string? Role { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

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
