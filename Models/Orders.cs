using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.Models
{
    public class Orders
    {
        [Key]
        public int OrderId { get; set; }
        public int? BooksId { get; set; }
        public Books? Books { get; set; }
        public int? Count { get; set; }
        public DateTime? DateOrder { get; set; }
        public DateTime? Delivery { get; set; }
        public int? AuthorsId { get; set; }
        public int? BuyersId { get; set; }
        public int? OrderCode { get; set; }
        public string? Status { get; set; }
    }
}
