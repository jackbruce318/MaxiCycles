using MaxiCycles.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using System.Net;

namespace MaxiCycles.Controllers
{
    public class BlogController : Controller
    {
        //create an instance of the dbCOntext
        private MaxiCyclesDbContext context = new MaxiCyclesDbContext();
        public ActionResult Index()
        {
            //get all posts, including their navigational properties such as author and category
            //order from newest to oldest
            var blogs = context.Posts
                .Include(p => p.PostCategory)
                .Include(p => p.User)
                .Include(p => p.Comments)
                .OrderByDescending(p => p.PostedAt);

            //send the list of categories over the index page so we can display them
            ViewBag.PostCategories = context.PostCategories.ToList();

            //send the blogs collection to the view named Index
            return View(blogs.ToList());
        }

        [HttpPost]
        public ViewResult Index(string SearchString)
        {
            ViewBag.PostCategories = context.PostCategories.ToList();
            var blogs = context.Posts.Include(p => p.PostCategory).Include(p => p.User).Where(p => p.PostCategory.Name.Equals(SearchString.Trim())).OrderByDescending(p => p.PostedAt);
            return View(blogs.ToList());
        }
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //Searches for and returns blog by ID
            Blog blog = context.Posts.Find(id);

            //find user who created blog using userid from blog instance
            var user = context.Users.Find(blog.UserId);  

            //find category by id

            var cat = context.PostCategories.Find(blog.CategoryID);

            //find comments by id and cast to a list
            var comments = context.Comments
                .Where(comment => comment.BlogId == id)
                .Include(comment=>comment.User)
                .ToList();


            //assign user to the user nav prop in blog
            blog.User = user;

            //assign category to the category nav prop in blog
            blog.PostCategory = (PostCategory)cat;

            //assign comments to the comments nav prop in blog
            blog.Comments = comments;

            //send blog model to the view
            return View(blog);
        }

        public ActionResult Edit()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "What we're all about.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Feel free to contact us by visiting us in person or calling us!";

            return View();
        }
    }
}