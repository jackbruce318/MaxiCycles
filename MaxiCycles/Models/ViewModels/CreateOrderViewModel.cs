using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MaxiCycles.Models.ViewModels
{
    public class CreateOrderViewModel
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }

        public double OrderTotal { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string PostCode { get; set; }
        public DateTime DeliveryDate { get; set; }

        [Display(Name = "Delivery Type")]
        public DeliveryType DeliveryType { get; set; }

        //Nav Properties

        public virtual ICollection<OrderLine> OrderLines { get; set; }

        public string UserId { get; set; }
   
        

        //Constructor

        public CreateOrderViewModel(Order order) 
        {
            OrderDate = DateTime.Now;
            OrderTotal = order.OrderTotal;
            OrderLines = order.OrderLines;
            OrderId = order.OrderId;

        }
    }
}