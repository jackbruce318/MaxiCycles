using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web;

namespace MaxiCycles.Models
{
    public class Product
    {
        [Key]
        public int productId { get; set; }

        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public double Price { get; set; }
        [Required]
        public int StockLevel { get; set; }

        public Product()
        {
            OrderLines = new List<OrderLine>();
        }

        //Navigational Properties
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public ProductCategory Category { get; set; }
        public virtual ICollection<OrderLine> OrderLines { get; set; }

    }
}