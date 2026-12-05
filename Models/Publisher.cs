using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Maistru_Raluca_Lab2.Models
{
    public class Publisher
    {
        public int ID { get; set; }
        [Required]
        public string PublisherName { get; set; }
        public ICollection<Book>? Books { get; set; }
    }
}