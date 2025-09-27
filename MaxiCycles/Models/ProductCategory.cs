using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MaxiCycles.Models
{
    public class ProductCategory : Category
    {
        public ProductCategory() 
        {
            Products = new List<Product>(); 
        }


        //Navigational Properties
        public virtual ICollection<Product> Products { get; set; }
    }
}