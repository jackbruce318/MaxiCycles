using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MaxiCycles.Models
{
    public class Comment
    {
        [Key]
        public int CommentID { get; set; }
        [Required]
        public string Title { get; set; }

        [DataType(DataType.MultilineText)]
        public string BodyText { get; set; }
        [DataType(DataType.DateTime)]
        [Display(Name = "Posted At")]
        public DateTime PostedAt { get; set; }

        //Navigational Properties
        [ForeignKey("User")]
        public string UserId { get; set; }
        [Display(Name = "Author")]
        public User User { get; set; }

        [ForeignKey("Blog")]
        public int BlogId { get; set; }
        public Blog Blog { get; set; }
    }
}