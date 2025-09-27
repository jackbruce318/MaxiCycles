using PayPal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using System.Web.Configuration;

namespace MaxiCycles.Models
{
    public class Card
    {
        [Key]
        public int CardId { get; set; }

        [Display(Name = "Name on Card")]
       
        public string CardHolderName { get; set; }
        

        [Display(Name = "Card Number")]
        public string CardNumber { get; set; }
        

        [Display(Name = "CVV2")]
        public string Cvv2 { get; set; }
       

        [Display(Name ="Expiry Month")]
        public int ExpiryMonth { get; set; }
        

        [Display(Name = "Expiry Year")]
        public int ExpiryYear { get; set; }
        

        public Card()
        {
            Orders = new List<Order>();
            CardType = new CardType();
        }

        //navigation properties
        public virtual ICollection<Order> Orders { get; set; }

        [ForeignKey("CardType")]
        [Display(Name = "Card Type")]
        public int CardTypeId { get; set; }
        public CardType CardType { get; set; }
    }
}