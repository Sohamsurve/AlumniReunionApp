using System.ComponentModel.DataAnnotations;

namespace BComAlumniReunionApp.Models
{
    public class tOTPVerificationDto
    {
     
        public int jOTPId { get; set; }
        [Required]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Mobile number must be 10 digits.")]
        public string sMobileNumber { get; set; }
        public string? sOTP { get; set; }
        public string? sEnteredOTP { get; set; }
        public bool bIsVerified { get; set; }

    }
    
}