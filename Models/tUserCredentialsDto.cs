using System.ComponentModel.DataAnnotations;
namespace BComAlumniReunionApp.Models
{
    public class tUserCredentialsDto
    {
        public int jId { get; set; }

        public int jUId { get; set; }

        [Required]
        public string sUserID { get; set; }

        [Required]
        public string sPassword { get; set; }
    }

    
}

