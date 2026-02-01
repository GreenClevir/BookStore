using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.Models
{
    public class Buyers
    {
        [Key]
        public int BuyersId { get; set; }
        [MaxLength(50)]
        public string? Login {  get; set; }
        [MaxLength(50)]
        public string? Password { get; set; }
        public ICollection<Orders>? Orders { get; set; }
    }
}
