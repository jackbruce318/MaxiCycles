using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MaxiCycles.Models
{
    public class PostCategory : Category
    {

        //Navigational Properties
        public List<Blog> Posts { get; set; }
    }
}