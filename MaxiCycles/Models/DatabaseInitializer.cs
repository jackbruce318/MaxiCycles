using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System.Runtime.ExceptionServices;
using Microsoft.Ajax.Utilities;
using Newtonsoft.Json.Linq;

namespace MaxiCycles.Models
{
    public class DatabaseInitializer:DropCreateDatabaseIfModelChanges<MaxiCyclesDbContext>
    {
        protected override void Seed(MaxiCyclesDbContext context)
        {
            base.Seed(context);

            //if there are no users stored in the Users table

            if (!context.Users.Any())
            {
                //first we are going to create some roles and store them in the roles table

                //to create and store roles we first need a role manager
                RoleManager<IdentityRole> roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));

                //if the Stock Controller role doesn't exist
                if (!roleManager.RoleExists("Stock Controller"))
                {
                    //then we create one
                    roleManager.Create(new IdentityRole("Stock Controller"));
                }

                if (!roleManager.RoleExists("Technician"))
                {
                    //then we create one
                    roleManager.Create(new IdentityRole("Technician"));
                }

                if (!roleManager.RoleExists("Accounts Clerk"))
                {
                    //then we create one
                    roleManager.Create(new IdentityRole("Accounts Clerk"));
                }

                if (!roleManager.RoleExists("Social Media Manager"))
                {
                    //then we create one
                    roleManager.Create(new IdentityRole("Social Media Manager"));
                }

                if (!roleManager.RoleExists("Manager"))
                {
                    //then we create one
                    roleManager.Create(new IdentityRole("Manager"));
                }

                if (!roleManager.RoleExists("Customer"))
                {
                    //then we create one
                    roleManager.Create(new IdentityRole("Customer"));
                }

                context.SaveChanges();



                //******************************** Create Users ********************************\\
                //to create users - members or employees - we need a usermanager

                UserManager<User> userManager = new UserManager<User>(new UserStore<User>(context));

                //Create a manager
                //create a manager employee

                var manager = new Employee
                {
                    UserName = "manager@maxicycles.com",
                    Email = "manager@maxicycles.com",
                    FirstName = "Anne",
                    LastName = "Miller",
                    Street = "48 Onthank Drive",
                    City = "Kilmarnock",
                    PostCode = "KA3 7QY",
                    RegisteredAt = DateTime.Now.AddYears(-5),
                    EmailConfirmed = true,
                };

                
                if (userManager.FindByName("manager@maxicycles.com") == null)
                {
                    //Super liberal password validation for seeds
                    userManager.PasswordValidator = new PasswordValidator()
                    {
                        RequireDigit = false,
                        RequiredLength = 1,
                        RequireLowercase = false,
                        RequireNonLetterOrDigit = false,
                        RequireUppercase = false
                    };

                    
                    
                    //add manager to the users table
                    userManager.Create(manager, "manager123"); //first parameter passes employee details, second creates their password
                    //assign it to the Manager role
                    userManager.AddToRole(manager.Id, "Manager");  //takes user ID and desired role as parameters
                }

                //Add a few employees
                

                var stuart = new Employee
                {
                    UserName = "scoombes@maxicycles.com",
                    Email = "scoombes@maxicycles.com",
                    FirstName = "Stuart",
                    LastName = "Coombes",
                    Street = "27 Lochnagar Road",
                    City = "Shieldmuir",
                    PostCode = "ML1 3IK",
                    RegisteredAt = DateTime.Now.AddYears(-2),
                    EmailConfirmed = true,
                };

                if (userManager.FindByName("scoombes@maxicycles.com") == null)
                {
                    
                    
                    //add stuart and the password to the users table
                    userManager.Create(stuart, "stock101");
                    //assign the stock controller role to Stuart
                    userManager.AddToRole(stuart.Id, "Stock Controller");
                }

                var jack = new Employee
                {
                    UserName = "jrb@maxicycles.com",
                    Email = "jrb@maxicycles.com",
                    FirstName = "Jack",
                    LastName = "Brownlie",
                    Street = "16 Kirk Rd",
                    City = "Wishaw",
                    PostCode = "ML2 8QS",
                    RegisteredAt = DateTime.Now.AddYears(-3),
                    EmailConfirmed = true,
                };

                if (userManager.FindByName("jrb@maxicycles.com") == null)
                {
                    
                    //add jack and the password to the users table
                    userManager.Create(jack, "tech1");
                    //assign the technician role to Jack
                    userManager.AddToRole(jack.Id, "Technician");
                }

                var chris = new Employee
                {
                    UserName = "ctw@maxicycles.com",
                    Email = "ctw@maxicycles.com",
                    FirstName = "Christopher",
                    LastName = "Winters",
                    Street = "67 Garten Walk",
                    City = "Motherwell",
                    PostCode = "ML1 8FA",
                    RegisteredAt = DateTime.Now.AddYears(-7),
                    EmailConfirmed = true,
                };

                if (userManager.FindByName("ctw@maxicycles.com") == null)
                {

                    //add chris and the password to the users table
                    userManager.Create(chris, "max1");
                    //assign the Accounts Clerk role to Chris
                    userManager.AddToRole(chris.Id, "Accounts Clerk");
                }

                var daniel = new Employee
                {
                    UserName = "dans@maxicycles.com",
                    Email = "dans@maxicycles.com",
                    FirstName = "Daniel",
                    LastName = "Smith",
                    Street = "23 Ork Road",
                    City = "Motherwell",
                    PostCode = "ML2 2WA",
                    RegisteredAt = DateTime.Now.AddYears(-7),
                    EmailConfirmed = true,
                };

                if (userManager.FindByName("dans@maxicycles.com") == null)
                {

                    //add daniel and the password to the users table
                    userManager.Create(daniel, "boyz1");
                    //assign the social media manager role to Daniel
                    userManager.AddToRole(daniel.Id, "Social Media Manager");
                }

               
                //Add a few customers

                var member = new Member
                {
                    UserName = "harry@gmail.com",
                    Email = "harry@gmail.com",
                    FirstName = "Harold",
                    LastName = "Saxon",
                    Street = "4 Drum St",
                    City = "London",
                    PostCode = "D10 6MS",
                    RegisteredAt = DateTime.Now.AddYears(-5),
                    EmailConfirmed = true,
                    
                };


                if (userManager.FindByName("harry@gmail.com") == null)
                {
                    
                    userManager.Create(member, "member1");
                    userManager.AddToRole(member.Id, "Customer");
                }


                var rose = new Member
                {
                    UserName = "rose@gmail.com",
                    Email = "rose@gmail.com",
                    FirstName = "Rose",
                    LastName = "Tyler",
                    Street = "10 Powell Street",
                    City = "London",
                    PostCode = "L45 9CE",
                    RegisteredAt = DateTime.Now.AddYears(-1),
                    EmailConfirmed = true,
                    

                };

                if (userManager.FindByName("rose@gmail.com") == null)
                {
                   
                    userManager.Create(rose, "customer2");
                    userManager.AddToRole(rose.Id, "Customer");
                }


                var alistair = new Member
                {
                    UserName = "alistair@gmail.com",
                    Email = "alistair@gmail.com",
                    FirstName = "Alistair",
                    LastName = "Lethbridge-Stewart",
                    Street = "UNIT HQ",
                    City = "London",
                    PostCode = "L56 3BG",
                    RegisteredAt = DateTime.Now.AddMonths(-10),
                    EmailConfirmed = true,
                    

                };

                if (userManager.FindByName("alistair@gmail.com") == null)
                {
                 
                    userManager.Create(alistair, "customer3");
                    userManager.AddToRole(alistair.Id, "Customer");
                }

                var ncuti = new Member
                {
                    UserName = "ncuti@gmail.com",
                    Email = "ncuti@gmail.com",
                    FirstName = "Ncuti",
                    LastName = "Gatwa",
                    Street = "15 Doctor St",
                    City = "Dundee",
                    PostCode = "D15 1NN",
                    RegisteredAt = DateTime.Now,
                    EmailConfirmed = true,
                    
                };

                if (userManager.FindByName("ncuti@gmail.com") == null)
                {
                
                    userManager.Create(ncuti, "customer4");
                    userManager.AddToRole(ncuti.Id, "Customer");
                }

                //A suspended customer

                var missy = new Member
                {
                    UserName = "missy@gmail.com",
                    Email = "missy@gmail.com",
                    FirstName = "Missy",
                    LastName = "Masterson",
                    Street = "10 St Paul St",
                    City = "Sheffield",
                    PostCode = "SH23 9HT",
                    RegisteredAt = DateTime.Now.AddYears(-1),
                    EmailConfirmed = true,
                    

                };

                if (userManager.FindByName("missy@gmail.com") == null)
                {
                    userManager.Create(missy, "darkwater1");
                    userManager.AddToRole(missy.Id, "Customer");
                }

                context.SaveChanges();

                //Seeding the Categories Table

                var postCat1 = new PostCategory() { Name = "Announcement" };
                var postCat2 = new PostCategory() { Name = "Review" };
                var postCat3 = new PostCategory() { Name = "Jobs" };

                //Add each to the categories table
                context.PostCategories.Add(postCat1);
                context.PostCategories.Add(postCat2);
                context.PostCategories.Add(postCat3);

                //save the changes to the database
                context.SaveChanges();

                //Seeding the posts tables
                var blog1 = new Blog()
                {
                    Title = "Lorem Ipsum Dolor Sit",
                    BodyText = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. " +
                    "Amet risus nullam eget felis eget nunc lobortis mattis. Feugiat in ante metus dictum at tempor commodo ullamcorper. " +
                    "Pellentesque habitant morbi tristique senectus et netus et. At volutpat diam ut venenatis tellus in metus. " +
                    "Vehicula ipsum a arcu cursus vitae congue mauris rhoncus aenean. Tortor at risus viverra adipiscing at. " +
                    "Sit amet facilisis magna etiam tempor. Elit ut aliquam purus sit amet. " +
                    "Placerat orci nulla pellentesque dignissim enim sit amet venenatis urna. " +
                    "Ut sem viverra aliquet eget sit. Sit amet aliquam id diam maecenas ultricies mi eget mauris. " +
                    "Leo a diam sollicitudin tempor. Blandit massa enim nec dui. " +
                    "Facilisis volutpat est velit egestas dui id.",

                    PostedAt = new DateTime(2019, 11, 21),
                    User = daniel,
                    PostCategory = postCat1

                };

                context.Posts.Add(blog1);

                var blog2 = new Blog()
                {
                    Title = "Lorem Ipsum Dolor Sit",
                    BodyText = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. " +
                    "Amet risus nullam eget felis eget nunc lobortis mattis. Feugiat in ante metus dictum at tempor commodo ullamcorper. " +
                    "Pellentesque habitant morbi tristique senectus et netus et. At volutpat diam ut venenatis tellus in metus. " +
                    "Vehicula ipsum a arcu cursus vitae congue mauris rhoncus aenean. Tortor at risus viverra adipiscing at. " +
                    "Sit amet facilisis magna etiam tempor. Elit ut aliquam purus sit amet. " +
                    "Placerat orci nulla pellentesque dignissim enim sit amet venenatis urna. " +
                    "Ut sem viverra aliquet eget sit. Sit amet aliquam id diam maecenas ultricies mi eget mauris. " +
                    "Leo a diam sollicitudin tempor. Blandit massa enim nec dui. " +
                    "Facilisis volutpat est velit egestas dui id.",

                    PostedAt = new DateTime(2019, 11, 21),
                    User = daniel,
                    PostCategory = postCat2

                };

                context.Posts.Add(blog2);

                var blog3 = new Blog()
                {
                    Title = "Lorem Ipsum Dolor Sit",
                    BodyText = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. " +
                    "Amet risus nullam eget felis eget nunc lobortis mattis. Feugiat in ante metus dictum at tempor commodo ullamcorper. " +
                    "Pellentesque habitant morbi tristique senectus et netus et. At volutpat diam ut venenatis tellus in metus. " +
                    "Vehicula ipsum a arcu cursus vitae congue mauris rhoncus aenean. Tortor at risus viverra adipiscing at. " +
                    "Sit amet facilisis magna etiam tempor. Elit ut aliquam purus sit amet. " +
                    "Placerat orci nulla pellentesque dignissim enim sit amet venenatis urna. " +
                    "Ut sem viverra aliquet eget sit. Sit amet aliquam id diam maecenas ultricies mi eget mauris. " +
                    "Leo a diam sollicitudin tempor. Blandit massa enim nec dui. " +
                    "Facilisis volutpat est velit egestas dui id.",

                    PostedAt = new DateTime(2019, 11, 21),
                    User = daniel,
                    PostCategory = postCat3

                };

                context.Posts.Add(blog3);
                context.SaveChanges();

                //seeding the comments table

                var comment1 = new Comment()
                {
                    Title = "RE: Blog1",
                    BodyText = "Thanks for sharing!",
                    PostedAt = new DateTime(2019, 11, 21),
                    User = member,
                    Blog = blog1
                };

                context.Comments.Add(comment1);

                var comment2 = new Comment()
                {
                    Title = "RE: Blog2",
                    BodyText = "We can't wait!",
                    PostedAt = new DateTime(2019, 11, 21),
                    User = alistair,
                    Blog = blog2
                };

                context.Comments.Add(comment2);

                var comment3 = new Comment()
                {
                    Title = "RE: Blog3",
                    BodyText = "Already looking forward to this!",
                    PostedAt = new DateTime(2019, 11, 21),
                    User = rose,
                    Blog = blog3
                };

                context.Comments.Add(comment3);
                context.SaveChanges();

                //seed categories
                var proCat1 = new ProductCategory()
                {
                    Name = "Bike"
                };

                context.ProductCategories.Add(proCat1);

                var proCat2 = new ProductCategory()
                {
                    Name = "Skateboard"
                };

                context.ProductCategories.Add(proCat2);

                var proCat3 = new ProductCategory()
                {
                    Name = "Accessories"
                };

                context.ProductCategories.Add(proCat3);
                context.SaveChanges();

                //seed products
                var product1 = new Product()
                {
                    Name = "BMX Bike",
                    Description = "This is a bmx bike.",
                    Price = 340.99,
                    StockLevel = 20,
                    Category = proCat1

                };

                context.Products.Add(product1);

                var product2 = new Product()
                {
                    Name = "Road Bike",
                    Description = "This is a road bike.",
                    Price = 659.99,
                    StockLevel = 10,
                    Category = proCat1

                };

                context.Products.Add(product2);

                var product3 = new Product()
                {
                    Name = "Bike Tyres",
                    Description = "This is a set of bike tyres.",
                    Price = 340.99,
                    StockLevel = 20,
                    Category = proCat1
                };

                context.Products.Add(product3);

                var product4 = new Product()
                {
                    Name = "Skateboard",
                    Description = "This is a skateboard.",
                    Price = 35.99,
                    StockLevel = 120,
                    Category = proCat2
                };

                context.Products.Add(product4);

                var product5 = new Product()
                {
                    Name = "Deck",
                    Description = "This is a deck.",
                    Price = 15.99,
                    StockLevel = 40,
                    Category = proCat2
                };

                context.Products.Add(product5);


                var product6 = new Product()
                {
                    Name = "Helmet",
                    Description = "This is a helmet.",
                    Price = 25.99,
                    StockLevel = 75,
                    Category = proCat3
                };

                context.Products.Add(product6);

                var product7 = new Product()
                {
                    Name = "Pads",
                    Description = "This is a set of pads.",
                    Price = 9.99,
                    StockLevel = 40,
                    Category = proCat3
                };

                context.Products.Add(product7);
                context.SaveChanges();

                //seed a few card types

                context.CardTypes.Add(new CardType()
                {
                    CardTypeName = "MasterCard"
                });

                context.CardTypes.Add(new CardType()
                {
                    CardTypeName = "Visa"
                });

                context.CardTypes.Add(new CardType()
                {
                    CardTypeName = "American Express"
                });

                context.CardTypes.Add(new CardType()
                {
                    CardTypeName = "MasterCard Debit"
                });

                var cardType = new CardType()
                {
                    CardTypeName = "Visa Debit"
                };

                context.CardTypes.Add(cardType);
                context.SaveChanges();

                //seed some cards

                var card1 = new Card
                {
                    CardHolderName = "Steven Fennel",
                    CardNumber = "1234567890123456",
                    Cvv2 = "124",
                    ExpiryMonth = 3,
                    ExpiryYear = 26,
                    CardType = cardType
                };
                context.Cards.Add(card1);
                context.SaveChanges();

                
                //seed bookings

                var bookings = new List<Booking>
            {
                new Booking
                {
                    Date = new DateTime(2024, 5, 4),
                    Message = "General bike tune-up",
                    TimeSlot = TimeSlot._9am,
                    Member = rose
                },
                new Booking
                {
                    Date = new DateTime(2024, 5, 4),
                    Message = "Brake replacement",
                    TimeSlot = TimeSlot._11am,
                    Member = alistair
                },
                new Booking
                {
                    Date = new DateTime(2024, 5, 5),
                    Message = "Tyre change",
                    TimeSlot = TimeSlot._1pm,
                    Member = missy
                },
                new Booking
                {
                    Date = new DateTime(2024, 5, 6),
                    Message = "Gear adjustment",
                    TimeSlot = TimeSlot._3pm,
                    Member = rose
                }
            };

                context.Bookings.AddRange(bookings);
                context.SaveChanges();



                
            }//end of if any users

            
            
        }//end of seed method

    }
}