using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MaxiCycles.Models.ViewModels
{
    public class OrderLineViewModel
    {
        //Attributes from Product Object
        public string ProductName { get; set; }
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Quantity cannot be less than 1")]
        [Range(1, int.MaxValue, ErrorMessage = "The Quantity must be at least 1.")]
        public int Quantity { get; set; }

        public decimal LineTotal { get; set; }

       
        //Navigational Properties:
        
        public Order Order { get; set; }
        public int OrderId { get; set; }
        public Product Product { get; set; }
        public int ProductId { get; set; }

        //Constructor

        public OrderLineViewModel(Product product, Order order)
        {

            OrderId = order.OrderId;
            ProductId = product.productId;
            Price = (decimal)product.Price;
            LineTotal = Quantity * Price;
            ProductName = product.Name;
            
            
            Order = order;
            Product = product;
            
        }



    }
}