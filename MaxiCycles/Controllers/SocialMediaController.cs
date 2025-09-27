using MaxiCycles.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace MaxiCycles.Controllers
{
    [Authorize(Roles = "Social Media Manager")]
    public class SocialMediaController : Controller
    {

        MaxiCyclesDbContext db = new MaxiCyclesDbContext();

        // GET: Employee
        public ActionResult Index()
        {
            //select all posts from the posts table
            //including the foreign keys category and user

            var blogs = db.Posts
                .Include(p => p.User)
                .Include(p => p.PostCategory);

            return View(blogs.ToList());
        }

        // GET: Employee/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Employee/Create
        public ActionResult Create()
        {
            //send the list of categories to the view using a viewbag
            //so user can select from a dropdown list
            ViewBag.CategoryID = new SelectList(db.PostCategories, "CategoryID", "Name");

            //return create view
            return View();
        }

        // POST: Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PostID, Title, BodyText, CategoryID")] Blog blog)
        {
            if (ModelState.IsValid)
            {
                //assign todays date and time for date posted
                blog.PostedAt = DateTime.Now;

                //assign logged in user as the author of the post
                blog.UserId = User.Identity.GetUserId();

                //add the blog to the posts table

                db.Posts.Add(blog);

                db.SaveChanges();

                return RedirectToAction("Index", "Blog");
            }

            //if the parameter post is null then send the list of categories to the view and try to create the post again
            ViewBag.CategoryID = new SelectList(db.PostCategories, "CategoryID", "Name", blog.CategoryID);
            //send the blog back to the create view
            return View(blog);
        }

        // GET: Employee/Edit/5
        //Form returns an instance of the post as well as an editable form so staff can make changes
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            //find blog by id from blogs table
            Blog blog = db.Posts.Find(id);

            if (blog == null)
            {
                return HttpNotFound();
            }

            //get a list of all categories
            //and send to list using a viewbag
            ViewBag.CategoryId = new SelectList(db.PostCategories, "CategoryId", "Name", blog.CategoryID);

            //send blog to edit view
            return View(blog);
        }

        // POST: Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "BlogId, Title, BodyText, CategoryID, UserId")] Blog blog)
        {
            if (ModelState.IsValid)
            {
                //record new date when post was edited
                blog.PostedAt = DateTime.Now;
                
                //updates the database
                db.Entry(blog).State = EntityState.Modified;
                //save changes to the database
                db.SaveChanges();
                //Redirects user to the index action which displays all posts
                return RedirectToAction("Index", "Blog");
            }

            //if the post parameter is null then we send the list of categories to the edit form 
            ViewBag.CategoryID = new SelectList(db.PostCategories, "CategoryID", "Name", blog.CategoryID);

            //return view to edit form
            return View(blog);
        }

        // GET: Employee/Delete/5
        public ActionResult Delete(int? id)
        {
            
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            //find blog by id from blogs table
            Blog blog = db.Posts.Find(id);

            //find the post category by searching through the table
            //for a category by id which is the foreign key in that blog
            var category = db.PostCategories.Find(blog.CategoryID);

            //assign category to the category nav prop in blog
            //in order to display the category name
            blog.PostCategory = (PostCategory)category;

            //if the post is a null object then return an http not found error
            if (blog == null) { return HttpNotFound(); }

            //otherwise return post to delete view
            return View(blog);
        }

        // POST: Employee/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            //find blog by id in the posts table
            Blog blog = db.Posts.Find(id);

            //remove post from posts table
            db.Posts.Remove(blog);

            //remove associated comments
            var removeComments = db.Comments.Where(Comment => Comment.BlogId == id).ToList();
            
            foreach(Comment comment in removeComments)
            {
                db.Comments.Remove(comment);
            }

            db.SaveChanges();

            return RedirectToAction("Details", "Blog", new {id = blog.BlogId});
        }

        
        public ActionResult DeleteComment(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //find comment by id

            Comment comment = db.Comments.Find(id);

            if (comment == null) { return HttpNotFound(); }

            return View(comment);
        }

        [HttpPost, ActionName("DeleteComment")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteCommentConfirmed(int id)
        {
            //find comment by id in the comments table
            Comment comment = db.Comments.Find(id);

            //remove comment from comment table
            db.Comments.Remove(comment);

            db.SaveChanges();

            return RedirectToAction("Index", "Home");
        }

        public ActionResult ViewAllCategories()
        {
            //return the ViewAllCategories view which displays a list of categories
            return View(db.PostCategories.ToList());
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            //find category by id in categories table
            Category category = db.PostCategories.Find(id);

            if (category == null)
            {
                return HttpNotFound();
            }

            //send the category to the details view

            return View(category);
        }

        public ActionResult CreateCategory(int id) 
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateCategory([Bind(Include = "CategoryID,Name")] PostCategory category)
        {
            if (ModelState.IsValid)
            {
                db.PostCategories.Add(category); //add new category to the table
                db.SaveChanges();
                return RedirectToAction("ViewAllCategories");
            }

            return View(category);
            
        }

        public ActionResult EditCategory(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            //search for category by id
            Category category = db.PostCategories.Find(id);

            if (category == null)
            {
                return HttpNotFound();
            }

            //send category to the editcategory view
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditCategory([Bind(Include ="CategoryID,Name")] Category category)
        {
            if (ModelState.IsValid)
            {
                db.Entry(category).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("ViewAllCategories");
            }

            return View(category);
        }

        public ActionResult DeleteCategory(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Category category = db.PostCategories.Find(id);

            if (category == null)
            {
                return HttpNotFound();

            }

            return View(category);

        }

        [HttpPost, ActionName("DeleteCategory")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteCategoryConfirmed(int id)
        {
            PostCategory category = db.PostCategories.Find(id);
            db.PostCategories.Remove(category);
            db.SaveChanges();
            return RedirectToAction("ViewAllCategories");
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
