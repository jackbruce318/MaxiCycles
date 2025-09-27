using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Data.Entity;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using MaxiCycles.Models;
using MaxiCycles.Models.ViewModels;
using System.Web.WebPages;
using System.Configuration;
using PayPal.Api;
using System.Security.Policy;
using System.Xml.Linq;


namespace MaxiCycles.Controllers
{
    //inherits from accountcontroller so that I can use register/login

    [Authorize(Roles = "Manager")] //this controller can be accessed only by the manager role
    public class AdminController : AccountController
    {
        //create a new instance of the database context
        MaxiCyclesDbContext db = new MaxiCyclesDbContext();
        public AdminController() : base()
        {

        }

        public AdminController(ApplicationUserManager userManager, ApplicationSignInManager signInManager)
            : base(userManager, signInManager)
        {

        }

        // GET: Admin
        public ActionResult Index()
        {
            //get all the staff and order them by registration date
            var users = db.Users.Where(u => u.UserName.EndsWith("@maxicycles.com")).OrderBy(u => u.RegisteredAt).ToList();

            //send the list of users to the view
            return View(users);
        }

        //Menu with different report options
        public ActionResult ReportMenu()
        {
            
            return View();
        }

        //Class to store product name and count for reports
        public class ProductCount
        {
            public string ProductName { get; set; }
            public int Count { get; set; }
        }

        public ActionResult LifetimeReport()
        {
            //get all the orderlines from the database and group them by product name
            var productCounts = db.OrderLines
            .Include(p => p.Product)
            .GroupBy(p => p.Product.Name)
            .Select(g => new ProductCount
            {
                //store the product name and the count of how many times it has been ordered
                ProductName = g.Key,
                Count = g.Count()
            })
            .ToList(); //convert the result to a list

            return View(productCounts);
        }

        public ActionResult MonthlyReport()
        {
            //filter the results to be from within the past month
            var oneMonthAgo = DateTime.Now.AddMonths(-1);

            //get all the orderlines from the database and group them by product name
            var productCounts = db.OrderLines
            .Include(p => p.Product)
            .GroupBy(p => p.Product.Name)
            .Select(g => new ProductCount
            {
                //store the product name and the count of how many times it has been ordered
                ProductName = g.Key,
                Count = g.Count()
            })
            .ToList();//convert the result to a list

            return View(productCounts);
        }

        public ActionResult WeeklyReport()
        {//filter the results to be from within the past week
            var oneMonthAgo = DateTime.Now.AddDays(-7);

            //get all the orderlines from the database and group them by product name
            var productCounts = db.OrderLines
            .Include(p => p.Product)
            .GroupBy(p => p.Product.Name)
            .Select(g => new ProductCount
            {
                //store the product name and the count of how many times it has been ordered
                ProductName = g.Key,
                Count = g.Count()
            })
            .ToList();//convert the result to a list
            
            return View(productCounts);
        }

        
        [HttpGet]
        public ActionResult CreateEmployee()
        {
            CreateEmployeeViewModel employee = new CreateEmployeeViewModel();

            //get all the roles from the database and store them as selectListItem so they can be displayed as a dropdown list
            var roles = db.Roles.Select(r => new SelectListItem
            {
                Text = r.Name,
                Value = r.Name

            }
            ).ToList();

            //assign the roles to the employee roles property
            employee.Roles = roles;

            //send the employee model to the view
            return View(employee);
        }

        public bool ValidEmail(string email)
        {
            //check if email is null, empty or does not end with @maxicycles.com
            //all staff emails must end with @maxicycles.com
            if (email == null || email == "" || !email.EndsWith("@maxicycles.com"))
            {
                return false;
            }

            var users = db.Users.ToList(); //get all the users from the database

            //check if the email already exists in the database
            foreach (User u in users)
            {
                if (u.Email == email)
                {
                    return false;
                }
            }

            return true;
        }

        [HttpPost]
        public ActionResult CreateEmployee(CreateEmployeeViewModel model)
        {
            //if model is not null
            if (ModelState.IsValid && ValidEmail(model.Email))
            {
                //build the employee
                Employee newEmployee = new Employee
                {
                    UserName = model.Email,
                    Email = model.Email,
                    EmailConfirmed = true,
                    Street = model.Street,
                    City = model.City,
                    PostCode = model.PostalCode,
                    PhoneNumber = model.PhoneNumber,
                    PhoneNumberConfirmed = true,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    RegisteredAt = DateTime.Now

                };

                //create user, and store in the database and pass the password to be hashed
                var result = UserManager.Create(newEmployee, model.Password);
                //if user was stored in the database successfully
                if (result.Succeeded)
                {
                    //then add user to the role selected
                    UserManager.AddToRole(newEmployee.Id, model.Role);
                    return RedirectToAction("Index", "Admin");

                }
            }

            //something is wrong so go back to the create employee view
            ViewBag.Error = "Error: Please enter valid details";

            var roles = db.Roles.Select(r => new SelectListItem
            {
                Text = r.Name,
                Value = r.Name

            }
            ).ToList();

            //assign the roles to the employee roles property
            model.Roles = roles;
            return View(model);
        }

        [Authorize(Roles = "Manager")]
        [HttpGet]
        public ActionResult EditStaff(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            //find employee in the database by id

            Employee staff = db.Users.Find(id) as Employee;

            if (staff == null)
            {
                return HttpNotFound();
            }

            //send employees details to the view

            return View(new EditEmployeeViewModel
            {
                Street = staff.Street,
                City = staff.City,
                FirstName = staff.FirstName,
                LastName = staff.LastName,
                PhoneNumber = staff.PhoneNumber,
                PostCode = staff.PostCode,
                
            });
        }

        //Post - Users/EditStaff / 5

        [Authorize(Roles = "Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditStaff(string id,
            [Bind(Include = "FirstName, LastName, Address,City, PostCode, PhoneNumber, Street")] EditEmployeeViewModel model)
        {
            if (ModelState.IsValid )
            {
                

                Employee staff = (Employee)await UserManager.FindByIdAsync(id); //find the user by id and cast it as an employee

                UpdateModel(staff);//update the new staff details by using the model

                IdentityResult result = await UserManager.UpdateAsync(staff);//update the new staff details in the database

                if (result.Succeeded)
                {

                    return RedirectToAction("Index", "Admin");
                }


            }

            ViewBag.Error = "Error: Please enter valid details";

            return View(model);
        }



        

        //GET users details
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            User user = db.Users.Find(id); //find user by id

            //validate user
            if (user == null)
            {
                return HttpNotFound();
            }

            //if user is valid then return details view
            else if (user is Employee)
            {
                return View("DetailsStaff", (Employee)user);
            }

            //if all else fails, throw up a big old error

            return HttpNotFound();
        }

        

        [HttpGet]
        public async Task<ActionResult> ChangeRole(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            //Can't change your own role
            if (id == User.Identity.GetUserId())
            {
                return RedirectToAction("Index", "Admin");
            }

            //get user by id
            User user = await UserManager.FindByIdAsync(id);
            //get users current role
            string oldRole = (await UserManager.GetRolesAsync(id)).Single(); //only ever a single role

            //get all the roles from the database and store them as selectedlistitems
            var items = db.Roles.Select(r => new SelectListItem
            {
                Text = r.Name,
                Value = r.Name,
                Selected = r.Name == oldRole

            }).ToList();

            //build the changeroleviewmodel object including list of roles
            //and send it to the view displaying the roles in a dropdown list with the users current role set as selected

            return View(new ChangeRoleViewModel
            {
                UserName = user.UserName,
                Roles = items,
                OldRole = oldRole,
            });
        }

        public async Task<ActionResult> ChangeRole(string id, [Bind(Include = "Role")] ChangeRoleViewModel model)
        {
            //Can't change your own role
            if (id == User.Identity.GetUserId())
            {
                return RedirectToAction("Index", "Admin");
            }

            if (ModelState.IsValid)
            {
                User user = await UserManager.FindByIdAsync(id); //GET USER BY ID

                //get users current role
                string oldRole = (await UserManager.GetRolesAsync(id)).Single(); //only ever a single role

                //if current role is the same as selected role then there is no point updating the database
                if (oldRole == model.Role)
                {
                    return RedirectToAction("Index", "Admin");
                }

                //Remove user from the old role first
                await UserManager.RemoveFromRoleAsync(id, oldRole);
                //now we are adding the user to the new role
                await UserManager.AddToRoleAsync(id, model.Role);

               

                return RedirectToAction("Index", "Admin");

            }

            return View(model);
        }

        public async Task<ActionResult> Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            //check we're not deleting our own account
            if (id == User.Identity.GetUserId())
            {
                return RedirectToAction("Index", "Admin");
            }

            //find user by id in the database

            User user = await UserManager.FindByIdAsync(id);

            if (user == null)
            {
                return HttpNotFound();
            }

            //DELETE USER
            await UserManager.DeleteAsync(user);

            return RedirectToAction("Index");


        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}