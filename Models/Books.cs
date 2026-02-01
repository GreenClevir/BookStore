using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.Models
{
    public class Books
    {
        [Key]
        public int BooksId { get; set; }
        [MaxLength(15)]
        public string? Artikule { get; set; }
        [MaxLength(50)]
        public string? Title { get; set; }
        public DateTime? CreatedAt { get; set; }
        [MaxLength(200)]
        public string? Description { get; set; }
        [MaxLength (20)]
        public string? Photo { get; set; }
        public Decimal? Price { get; set; }
        public string? Authors { get; set; }
        public ICollection<Orders>? Orders { get; set; }
    }
}
