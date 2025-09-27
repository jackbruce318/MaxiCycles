using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MaxiCycles.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Display(Name = "Work Required")]
        [Required]
        public string Message { get; set; }

        [Display(Name = "Time Slot")]
        public TimeSlot TimeSlot { get; set; }

        //Navigational Properties

        [ForeignKey("Member")]
        public string UserId { get; set; }
        public Member Member { get; set; }


    }

    public enum TimeSlot {
        
        _9am, _11am, _1pm, _3pm
    }
}