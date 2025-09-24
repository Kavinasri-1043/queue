using System.ComponentModel.DataAnnotations;

namespace sample.Models
{
    public class Category
    {
        [Key]
        public string Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Age { get; set; }
        [Required]
        public string Mobile_number { get; set; }
        [Required]
        public string Location { get; set; }
    }
}
