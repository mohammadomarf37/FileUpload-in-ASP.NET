using System.ComponentModel.DataAnnotations;

namespace FileUpload.Models
{
    public class Files
    {
        [Key]
        public int id { get; set; }
        public string username { get; set; }
        public string fileName { get; set; }
        public string filePath { get; set; }

    }
}
