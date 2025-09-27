using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.DynamicData;
using System.Web.Mvc;
using MaxiCycles.Models;
using Microsoft.AspNet.Identity;

namespace MaxiCycles.Controllers
{
    [Authorize]
    public class BookingsController : Controller
    {
        
        private readonly MaxiCyclesDbContext db = new MaxiCyclesDbContext();

        // GET: Bookings
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult StaffIndex()
        {
            var bookings = db.Bookings.Include(b => b.Member).ToList(); //Gets all bookings, show member emails
            return View(bookings);
        }

        // GET: Bookings/Details/5
        public ActionResult Details()
        {

            var UserName = (User.Identity.GetUserName()); //Gets the current user's username

            //Gets all bookings belonging to the current user
            List<Booking> Bookings = db.Bookings.Where(b => b.Member.UserName == UserName).ToList();
            if (Bookings == null)
            {
                return HttpNotFound();
            }
            return View(Bookings);
        }

        // GET: Bookings/Create
        [HttpGet]
        public ActionResult Create()
        {
            //iterates through options in enum and stores them in list
            var enumData = from TimeSlot e in Enum.GetValues(typeof(TimeSlot))
                           select new SelectListItem
                           {
                               Text = e.ToString(),
                               Value = e.ToString()
                           };

            //Puts the list of Time Options in the ViewBag
            ViewBag.SlotList = new SelectList(enumData, "Value", "Text");

            if (User.IsInRole("Technician"))
            {
                var users = db.Users.Where(u => !u.UserName.EndsWith("@maxicycles.com")).ToList();
                ViewBag.UserId = new SelectList(users, "Id", "UserName");
            }
            return View();
        }

        // POST: Bookings/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "BookingId,Date,TimeSlot,Message,UserId")] Booking booking)
        {
            //iterates through options in enum and stores them in list
            var enumData = from TimeSlot e in Enum.GetValues(typeof(TimeSlot))
                           select new SelectListItem
                           {
                               Text = e.ToString(),
                               Value = e.ToString()
                           };

            //Puts the list of Time Options in the ViewBag
            ViewBag.SlotList = new SelectList(enumData, "Value", "Text");

            //if the booking is valid - timeslot is available

            if (ValidBooking(booking))
            {
                //if the model is valid
                if (ModelState.IsValid)
                {
                    //if the user isn't a technician, then the booking is assigned to the current user because they
                    //are booking it for themselves
                    if (!User.IsInRole("Technician"))
                    {
                        var UserName = (User.Identity.GetUserName());

                        booking.Member = (Member)db.Users.FirstOrDefault(u => u.UserName.Equals(UserName));
                    }
                    

                    db.Bookings.Add(booking);
                    db.SaveChanges();
                    //if user is not technician, they go back to customer booking home
                    if (!User.IsInRole("Technician"))
                    {
                        return RedirectToAction("Index");
                    }
                    //if user is technician, they go back to staff booking home
                    else
                    {
                        return RedirectToAction("StaffIndex");
                    }
                    
                }
                //if the user is a technician, they can assign the booking to a user
                //so load the list of customers
                if (User.IsInRole("Technician"))
                {
                    var users = db.Users.Where(u => !u.UserName.EndsWith("@maxicycles.com")).ToList();
                    ViewBag.UserId = new SelectList(users, "Id", "UserName");
                }

                return View(booking);
            }

            else
            {
                //if the user is a technician, they can assign the booking to a user
                //so load the list of customers
                if (User.IsInRole("Technician"))
                {
                    var users = db.Users.Where(u => !u.UserName.EndsWith("@maxicycles.com")).ToList();
                    ViewBag.UserId = new SelectList(users, "Id", "UserName");
                }
                ViewBag.Error = "TimeSlot Unavailable";
                return View(booking);
            }
            

            
            
        }

        //method to check if the chosen timeslot is available
        public bool ValidBooking(Booking currentBooking)
        {
            //get all bookings on the same date
            List<Booking> bookings = db.Bookings.Where(b => b.Date == currentBooking.Date).ToList();

            //check if the timeslot is already taken
            foreach (Booking b in bookings)
            {
                if(currentBooking.TimeSlot == b.TimeSlot)
                {
                    return false;
                }
            }

            return true;
        }

        // GET: Bookings/Edit/5
        [Authorize(Roles = "Technician")]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //get the booking by id and include the member details
            Booking booking = db.Bookings.Include(b => b.Member).SingleOrDefault(b => b.BookingId == id);

            if (booking == null)
            {
                return HttpNotFound();
            }
            //get all the users which are not staff
            var users = db.Users.Where(u => !u.UserName.EndsWith("@maxicycles.com")).ToList();
            ViewBag.UserId = new SelectList(users, "Id", "UserName", booking.UserId);
            return View(booking);
        }

        // POST: Bookings/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Technician")]
        public ActionResult Edit(Booking booking)
        {
            //check if the booking is valid
            if (ValidBooking(booking))
            {
                if (ModelState.IsValid)
                {
                    db.Entry(booking).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("StaffIndex");
                }
                //get all the users which are not staff
                var users = db.Users.Where(u => !u.UserName.EndsWith("@maxicycles.com")).ToList();
                ViewBag.UserId = new SelectList(users, "Id", "UserName", booking.UserId);
                return View(booking);
            }

            //if booking is invalid
            else
            {
                //give error message and return list of users for selection
                ViewBag.Error = "TimeSlot Unavailable";
                var users = db.Users.ToList();
                ViewBag.UserId = new SelectList(users, "Id", "UserName", booking.UserId);
                return View(booking);
            }
            
        }

        

        // GET: Bookings/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //find the booking by id
            Booking booking = db.Bookings.Find(id);
            if (booking == null)
            {
                return HttpNotFound();
            }
            return View(booking);
        }

        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            //find booking by id and remove it
            Booking booking = db.Bookings.Find(id);
            db.Bookings.Remove(booking);
            db.SaveChanges();
            if (User.IsInRole("Technician"))
            {
                return RedirectToAction("StaffIndex");
            }
            else
            {
                return RedirectToAction("Index");
            }
            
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
