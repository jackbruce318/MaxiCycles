using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using MaxiCycles.Models;
using Microsoft.AspNet.Identity;

namespace MaxiCycles.Controllers
{
    public class ProductsController : Controller
    {
        private readonly MaxiCyclesDbContext db = new MaxiCyclesDbContext();
        private Order currentOrder;

        // GET: Products
        public ActionResult Index(int? id)
        {
            //if an order id has been passed through
            if (id != null)
            {
                //find order with that id and set it as the users current order
                currentOrder = db.Orders.Find(id);
            }
            else
            {
                //otherwise create a new order
                currentOrder = new Order()
                {
                    DeliveryDate = DateTime.Now,
                    Card = new Card()
                    {
                        CardType = new CardType()
                    }

                };

                db.Orders.Add(currentOrder);
                db.SaveChanges();
            }

            
            ViewBag.OrderId = currentOrder.OrderId;

            //show list of products
            return View(db.Products.Include(p => p.Category).ToList());
        }

        

        

        // GET: Products/Details/5
        public ActionResult Details(int? id, int orderId)
        {
            //find product by id and display details
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            //pass through order id to keep current order coherency

            ViewBag.OrderId = orderId;

            return View(product);
        }

        [Authorize(Roles = "Stock Controller")]
        public ActionResult Menu()
        {
            //staff menu
            //show list of products
            return View(db.Products.Include(p => p.Category).ToList());
        }


        // GET: Products/Create
        [Authorize(Roles = "Stock Controller")]
        public ActionResult Create()
        {
            ViewBag.categories = db.ProductCategories.ToList();
            //return view with list of categories to place product in
            return View();
        }

        // POST: Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Stock Controller")]
        public ActionResult Create([Bind(Include = "productId, CategoryId, Name,Description,Price,StockLevel")] Product product)
        {
            if (ModelState.IsValid)
            {
                //add product to database
                db.Products.Add(product);
                db.SaveChanges();
                return RedirectToAction("Menu");
            }
            //if model state is invalid return to view with list of categories
            ViewBag.categories = db.ProductCategories.ToList();
            return View(product);
        }

        // GET: Products/Edit/5
        [Authorize(Roles = "Stock Controller")]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //find product by id and return categories to choose from
            Product product = db.Products.Find(id);
            ViewBag.categories = db.ProductCategories.ToList();
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // POST: Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Stock Controller")]
        public ActionResult Edit([Bind(Include = "productId, categoryId , Name,Description,Price,StockLevel")] Product product)
        {
            if (ModelState.IsValid)
            {
                //if model state is valid update product in database
                db.Entry(product).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Menu");
            }
            ViewBag.categories = db.ProductCategories.ToList();
            return View(product);
        }

        // GET: Products/Delete/5
        [Authorize(Roles = "Stock Controller")]
        public ActionResult Delete(int? id)
        {
            //find product by id
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Stock Controller")]
        public ActionResult DeleteConfirmed(int id)
        {
            //find product by id and delete it
            Product product = db.Products.Find(id);
            db.Products.Remove(product);
            db.SaveChanges();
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
