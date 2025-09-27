using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using MaxiCycles.Models;
using MaxiCycles.Models.ViewModels;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace MaxiCycles.Controllers
{
    //Accessible only to users with the role "Accounts Clerk"
    [Authorize(Roles = "Accounts Clerk")]
    public class AccountsClerkController : AccountController
    {
        //create a new instance of the database
        private MaxiCyclesDbContext db = new MaxiCyclesDbContext();

        // GET: AccountsClerk
        public ActionResult Index()
        {
            //get all the customers and order them by registration date
            var users = db.Users.Where(u => !u.UserName.EndsWith("@maxicycles.com")).OrderBy(u => u.RegisteredAt).ToList();

            //send the list of users to the view
            return View(users);
        }
        // GET: AccountsClerk/Details/5
        public ActionResult Details(string id)
        {
            //validate the id
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //find the user by id in the database
            User user = db.Users.Find(id);
            //check if the user exists
            if (user == null)
            {
                return HttpNotFound();
            }
            return View(user);
        }

        // GET: AccountsClerk/Create
        public ActionResult Create()
        {
            return View();
        }

        public bool ValidEmail(string email)
        {
            //check if the email is null or empty
            if (email == null || email == "")
            {
                return false;
            }

            //get all the users from the database
            var users = db.Users.ToList();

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

        // POST: AccountsClerk/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,FirstName,LastName,Street,City,PostCode,RegisteredAt,Email,Password,EmailConfirmed,UserName")] Member user)
        {
            //check if the model is valid and the email is valid
            if (ModelState.IsValid && ValidEmail(user.Email))
            {
                //create a new user
                //set the username to the email
                user.UserName = user.Email;

                //set the registered date to now
                user.RegisteredAt = DateTime.Now;

                //set user role to customer
                var customerRole = db.Roles.FirstOrDefault(r => r.Name == "Customer");

                //add user to role
                var userRole = new IdentityUserRole
                {
                    RoleId = customerRole.Id,
                    UserId = user.Id
                };
                user.Roles.Add(userRole);

                db.Users.Add(user);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            //error message
            ViewBag.Error = "Error: Please enter valid details";
            return View(user);
        }

        
        [HttpGet]
        public ActionResult EditCustomer(string id)
        {
            //validate the id
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }


            Member customer = db.Users.Find(id) as Member; //find user by id in the database and return it as a customer

            if (customer == null)
            {
                return HttpNotFound();
            }

            //send customers details to the view

            return View(new EditCustomerViewModel
            {
                Street = customer.Street,
                City = customer.City,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                PhoneNumber = customer.PhoneNumber,
                PostCode = customer.PostCode
            });
        }

        //Post - Users/EditStaff / 5

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditCustomer(string id,
            [Bind(Include = "FirstName, LastName, Address,City, PostCode, PhoneNumber, Street")] EditCustomerViewModel model)
        {
            if (ModelState.IsValid)
            {
                Member customer = (Member)await UserManager.FindByIdAsync(id); //find the user by id and cast it as a customer

                UpdateModel(customer);//update the new customer details by using the model

                IdentityResult result = await UserManager.UpdateAsync(customer);//update the new customer details in the database

                if (result.Succeeded)
                {

                    return RedirectToAction("Index", "AccountsClerk");
                }


            }

            return View(model);
        }

        // GET: AccountsClerk/Delete/5
        public async Task<ActionResult> Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            //check we're not deleting our own account
            if (id == User.Identity.GetUserId())
            {
                return RedirectToAction("Index", "AccountsClerk");
            }

            //find user by id in the database

            User user = await UserManager.FindByIdAsync(id);

            if (user == null)
            {
                return HttpNotFound();
            }

            //delete users comments and bookings in order to keep the database clean
            var commentsToDelete = db.Comments.Where(c => c.UserId == id).ToList();
            var bookingsToDelete = db.Bookings.Where(c => c.UserId == id).ToList();
            

            db.Comments.RemoveRange(commentsToDelete);
            db.Bookings.RemoveRange(bookingsToDelete);
            await db.SaveChangesAsync();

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
