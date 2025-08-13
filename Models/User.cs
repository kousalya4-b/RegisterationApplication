using System.ComponentModel.DataAnnotations;

namespace RegisterationApplication.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, StringLength(50)] public string FirstName { get; set; } = string.Empty;
        [Required, StringLength(50)] public string LastName { get; set; } = string.Empty;
        [StringLength(20)] public string PhoneNumber { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string UserName { get; set; } = string.Empty;

        [Required, StringLength(256)]
        public string Password { get; set; } = string.Empty;

        [StringLength(20)] public string ZipCode { get; set; } = string.Empty;
        [StringLength(50)] public string City { get; set; } = string.Empty;
        [StringLength(50)] public string State { get; set; } = string.Empty;
        public List<Customer> Customers { get; set; } = new List<Customer>();
    }
}
