using System.ComponentModel.DataAnnotations;

namespace FrontBack.Models
{
    public class Blog : BaseEntity
    {
        //[MaxLength(30, ErrorMessage = "Agilli ol inspektden artirma")]
        public  string Image { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
