using System.ComponentModel.DataAnnotations;

namespace AzureSpookyLogic.Models
{
    public class RegistrationModel
    {
        [Required]
        [StringLength(30)]
        public string Id { get; set; } = "";

        [Required]
        [StringLength(40)]
        public string Name { get; set; } = "";

        [Required]
        [EmailAddress]
        [StringLength(50)]
        public string Email { get; set; } = "";

        [Required]
        [RegularExpression(@"^[6-9]\d{9}$",
            ErrorMessage = "Enter a valid 10-digit Indian mobile number.")]
        public string Phone { get; set; } = "";
    }
}