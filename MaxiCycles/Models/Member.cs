using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Web;

namespace MaxiCycles.Models
{
    public class Member:User
    {
        public Member() : base()
        {
            Orders = new List<Order>();
            Cards = new List<Card>();
        }

        //Navigational Properties
        public virtual ICollection<Order> Orders { get; set; }
        public virtual ICollection<Booking> Bookings { get; set; }
        public virtual ICollection<Card> Cards { get; set; }
    }

}