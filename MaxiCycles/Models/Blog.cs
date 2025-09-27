using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MaxiCycles.Models
{
    public class Blog
    {

        [Key]
        public int BlogId { get; set; }
        [Required]
        public string Title { get; set; }

        [DataType(DataType.MultilineText)]
        [Display(Name = "Content")]
        public string BodyText { get; set; }
        [DataType(DataType.DateTime)]
        [Display(Name ="Posted At:")]
        public DateTime PostedAt { get; set; }

        //Navigational Properties
        [ForeignKey("User")]
        public string UserId { get; set; }
        public User User { get; set; }



        [ForeignKey("PostCategory")]
        [Display(Name = "Category")]
        public int CategoryID { get; set; }
        public PostCategory PostCategory { get; set; }

        public List<Comment> Comments { get; set; }

    }
}