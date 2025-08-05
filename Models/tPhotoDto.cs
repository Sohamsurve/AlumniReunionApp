using System.ComponentModel.DataAnnotations;

namespace BComAlumniReunionApp.Models
{
    public class tPhotoDto
    {
        public int jPhotoId { get; set; }

        public int jUId { get; set; }

        public byte[] abPhoto { get; set; }

        public string sPhotoType { get; set; }

        public DateTime dtUploadDate { get; set; }
    }


}
