using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MaxiCycles.Models
{
    public class Employee : User
    {
        public List<Blog> Posts { get; set; }


    }

}