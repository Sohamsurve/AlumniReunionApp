using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;

namespace BComAlumniReunionApp.Models
{
    
    public class AdminViewModel
    {
        public int jUId { get; set; }
        public string? sFirstName { get; set; }
        public string? sMiddleName { get; set; }
        public string? sLastName { get; set; }
        public string? sGender { get; set; }
        public string? cDivision { get; set; }
        public string? sEmailID { get; set; }
        public string? sMobileNumber1 { get; set; }

        public string? sCity { get; set; }
        public string? sUserStatus { get; set; }
        public string? sAdminRemark { get; set; }
        public int? jTotalRequests { get; set; }
        public int? jApprovedCount { get; set; }
        public int? jRejectedCount { get; set; }
        public int? jHoldCount { get; set; }

    }
}