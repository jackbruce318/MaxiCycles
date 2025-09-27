using MaxiCycles.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Net;
using System.Data.Entity;

namespace MaxiCycles.Controllers
{
    [Authorize(Roles = "Customer, Social Media Manager")]
    public class MemberController : Controller
    {
        MaxiCyclesDbContext db = new MaxiCyclesDbContext();

        // GET: Member
        public ActionResult Index()
        {
            return View();
        }

        // GET: Member/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Member/Create
        [Authorize]
        public ActionResult Create(int? id)
        {

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            ViewBag.BlogID = id;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Title, BodyText")] Comment comment, int currentId)
        {

            
            if (ModelState.IsValid)
            {
                //assign todays date and time for date posted
                comment.PostedAt = DateTime.Now;

                //assign logged in user as the author of the post
                comment.UserId = User.Identity.GetUserId();

                

                //assign current blogID as foreign key in the comment
                comment.BlogId = currentId;

                //add the comment to the comment table

                db.Comments.Add(comment);

                db.SaveChanges();

                return RedirectToAction("Details", "Blog", new {id = currentId});
            }

            //send the comment back to the create view
            return View(comment);
        }

        // GET: Employee/Edit/5
        //Form returns an instance of the post as well as an editable form so staff can make changes
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            //find comment by id from comment table
            Comment comment = db.Comments.Find(id);

            if (comment == null)
            {
                return HttpNotFound();
            }

            
            //send comment to edit view
            return View(comment);
        }

        // POST: Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CommentID, Title, BodyText, BlogId, Blog, User")] Comment comment)
        {
            if (ModelState.IsValid)
            {
                
                //record new date when post was edited
                comment.PostedAt = DateTime.Now;
                //gets the id of logged in user and uses it as a foreign key in the blog
                comment.UserId = User.Identity.GetUserId();
                //updates the database
                db.Entry(comment).State = EntityState.Modified;
                //save changes to the database
                db.SaveChanges();
                //Redirects user to the index action which displays all posts
                return RedirectToAction("Details","Blog", new {id = comment.BlogId});
            }

            
            //return view to edit form
            return View(comment);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Comment comment = db.Comments.Find(id);

            if (comment == null) { return HttpNotFound(); }

            return View(comment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteCommentConfirmed(int id)
        {
            //find comment by id in the comments table
            Comment comment = db.Comments.Find(id);

            //remove comment from comment table
            db.Comments.Remove(comment);

            db.SaveChanges();

            return RedirectToAction("Details", "Blog", new {id = comment.BlogId});
        }
    }
}
