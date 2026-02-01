using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.Models
{
    public class Authors
    {
        [Key]
        public int AuthorsId { get; set; }
        [MaxLength(50)]
        public string? Name { get; set; }
        [MaxLength(250)]
        public string? Biography { get; set; }
        public ICollection<Books>? Books { get; set; }
    }
}
