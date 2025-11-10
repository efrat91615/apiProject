using System.ComponentModel.DataAnnotations;

namespace WebApiShop.Properties
{
    public class User
    {
        public int UserId { get; set; }

        //[StringLength(8, ErrorMessage = "password Can be between 4 till 8 chars", MinimumLength = 4), Required]
        public int Password { get; set; }

        //[EmailAddress, Required]
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
