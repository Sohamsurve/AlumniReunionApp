using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;

namespace BComAlumniReunionApp.Models
{
    public class tUsersDto
    {
        public int jUId { get; set; }
        [Required]
        public string sFirstName { get; set; }
        [Required]
        public string sMiddleName { get; set; }
        [Required]
        public string sLastName { get; set; }
        [Required]
        public string sGender { get; set; }
        [Required]
        public DateOnly dtDoB { get; set; }
        [Required]
        public char cDivision { get; set; }
        [Required]
        public string sMobileNumber1 { get; set; }
        public string sMobileNumber2 { get; set; }
        [Required]
        public string sEmailID { get; set; }
        public string? sQualification { get; set; }
        public string? sMaritalStatus { get; set; }
        public int? jNoOfChildren { get; set; }
        [Required]
        public int jCId { get; set; }
        public string? sCity { get; set; }
        [Required]
        public string sProfessionalStatus { get; set; }
        public string? sBusinessOrCompanyName { get; set; }
        [Required]
        public string sUserStatus { get; set; }
        public string? sAdminRemark { get; set; }



    }
}