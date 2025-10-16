using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NIAS.Models
{
    public class NewsImage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string ImagePath { get; set; }

        public int NewsEventId { get; set; }

        [ForeignKey("NewsEventId")]
        public NewsEvent NewsEvent { get; set; }
    }
}
