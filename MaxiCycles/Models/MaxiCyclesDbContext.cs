using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace MaxiCycles.Models
{
    public class MaxiCyclesDbContext : IdentityDbContext<User>
    {
        public DbSet<Blog> Posts { get; set; }
        public DbSet<PostCategory> PostCategories { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderLine> OrderLines { get; set; }       
        public DbSet<Card> Cards { get; set; }
        public DbSet<CardType> CardTypes { get; set; }
        public DbSet<Booking> Bookings { get; set; }   

        public MaxiCyclesDbContext()
            : base("MaxiCyclesConnection", throwIfV1Schema: false)
        {
            Database.SetInitializer(new DatabaseInitializer());
        }

        public static MaxiCyclesDbContext Create()
        {
            return new MaxiCyclesDbContext();
        }

        
    }
}