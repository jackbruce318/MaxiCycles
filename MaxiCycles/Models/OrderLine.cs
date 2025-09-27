using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MaxiCycles.Models
{
    public class OrderLine
    {
        [Key]
        public int OrderLineId { get; set; }
        [Display(Name = "Product Name")]
        public string ProductName { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage ="Quantity must be more than 0")]
        public int Quantity { get; set; }
        public double Price { get; set; }

        [Display(Name = "Amount")]
        public double LineTotal { get; set; }

        //Navigational Properties
        [ForeignKey("Order")]
        public int OrderId { get; set; }
        public Order Order { get; set; }

        [ForeignKey("Product")]
        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}