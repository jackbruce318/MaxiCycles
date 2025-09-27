using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using System.Web.Configuration;

namespace MaxiCycles.Models
{
    public class Order
    {
        [Key]
        [Display(Name = "Order ID")]
        
        public int OrderId { get; set; }

        [Display(Name = "Date")]
        public DateTime OrderDate { get; set; }

        [Display(Name = "Date Cancelled")]
        public DateTime? DateCancelled { get; set; }

        [Display(Name = "Total")]
        public double OrderTotal { get; set; }

        [Display(Name = "Paid")]
        public bool IsPaid { get; set; }

        [Display(Name ="Address Line 1")]
        public string Address1 { get; set; }

        [Display(Name = "Address Line 2")]
        public string Address2 { get; set; }
        [Display(Name = "Postal Code")]
        public string PostCode { get; set; }
        [Display(Name = "Preferred Delivery Date")]
        [DataType(DataType.Date)]
        public DateTime ? DeliveryDate { get; set; }

        [Display(Name = "Delivery Type")]
        public DeliveryType DeliveryType { get; set; }

        public OrderStatus OrderStatus { get; set; }

        public bool Cancellable { get; set; }

        public Order() 
        {
            OrderLines = new List<OrderLine>();
            OrderDate = DateTime.Now;
            OrderStatus = OrderStatus.Pending;
            Card = new Card()
            {
                CardType = new CardType()
            };
            CardId = Card.CardId;
        }

        

        //Navigational Properties
        public virtual ICollection<OrderLine> OrderLines { get; set; }

        [ForeignKey("Member")]
        public string UserId { get; set; }
        public Member Member { get; set; }

        [ForeignKey("Card")]
        public int CardId { get; set; }
        public Card Card { get; set; }

       
    }

    public enum OrderStatus { Pending, Placed, Posted, OutForDelivery, Delivered , Cancelled }
    public enum DeliveryType { Standard, NextDay}
}