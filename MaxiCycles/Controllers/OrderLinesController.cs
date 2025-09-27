using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using MaxiCycles.Models;
using MaxiCycles.Models.ViewModels;
using MaxiCycles.Controllers;
using PayPal.Api;
using Order = MaxiCycles.Models.Order;
using Microsoft.AspNet.Identity;

namespace MaxiCycles.Controllers
{

    public class OrderLinesController : Controller
    {

        
        private readonly MaxiCyclesDbContext db = new MaxiCyclesDbContext();

        // GET: OrderLines
        public ActionResult Index()
        {
            
            var orderLines = db.OrderLines.Include(o => o.Order).Include(o => o.Product);
            return View(orderLines.ToList());
        }

        // GET: OrderLines/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            OrderLine orderLine = db.OrderLines.Find(id);
            if (orderLine == null)
            {
                return HttpNotFound();
            }
            return View(orderLine);
        }

        // GET: OrderLines/Create
        public ActionResult Create(int productId, int OrderId)
        {
            //find product and order by id

            Product product = db.Products.Find(productId);
            Order order = db.Orders.Find(OrderId);
            
            if(product == null)
            {
                return HttpNotFound();
            }

            if (order == null)
            {
                return HttpNotFound();
            }
            //construct view model with product and order
            OrderLineViewModel viewModel = new OrderLineViewModel(product, order);

            return View(viewModel);
        }

        // POST: OrderLines/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "OrderLineId,Quantity, ProductName,Price,LineTotal,OrderId,ProductId")] OrderLine orderLine)
        {

            var quantityChecker = ValidQuantity(orderLine.Quantity, orderLine.ProductId);

            if (!quantityChecker.isValid)
            {
                //give error message
                ModelState.AddModelError("Quantity", quantityChecker.errorMessage);

                //need to use newViewModel variable name because viewModel makes the program kill itself
                //for no reason
                OrderLineViewModel newViewModel = loadViewModel(orderLine);
                return View(newViewModel);
            }

            
            if (ModelState.IsValid)
            {
                //Calculate line total
                orderLine.LineTotal = orderLine.Price * orderLine.Quantity;

                Order currentOrder = db.Orders.Find(orderLine.OrderId);


                //add to order total
                currentOrder.OrderTotal += orderLine.LineTotal;
                

                //without the associated order being saved first

                db.OrderLines.Add(orderLine);
                db.SaveChanges();


                //modify stock level
                Product currentProduct = db.Products.Find(orderLine.ProductId);
                currentProduct.StockLevel = currentProduct.StockLevel - orderLine.Quantity;
                db.Entry(currentProduct).State = EntityState.Modified;
                db.SaveChanges();

                return RedirectToAction("Index", "Products" , new {id = currentOrder.OrderId});
            }

            OrderLineViewModel viewModel = loadViewModel(orderLine);

            return View(viewModel);
        }

        // GET: OrderLines/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            OrderLine orderLine = db.OrderLines.Find(id);
            if (orderLine == null)
            {
                return HttpNotFound();
            }
            ViewBag.OrderId = new SelectList(db.Orders, "OrderId", "UserId", orderLine.OrderId);
            ViewBag.ProductId = new SelectList(db.Products, "productId", "Name", orderLine.ProductId);
            return View(orderLine);
        }

        // POST: OrderLines/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "OrderLineId,Quantity,Price,LineTotal,OrderId,ProductId")] OrderLine orderLine)
        {
            if (ModelState.IsValid)
            {
                db.Entry(orderLine).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.OrderId = new SelectList(db.Orders, "OrderId", "UserId", orderLine.OrderId);
            ViewBag.ProductId = new SelectList(db.Products, "productId", "Name", orderLine.ProductId);
            return View(orderLine);
        }

        private OrderLineViewModel loadViewModel(OrderLine orderLine)
        {
            Product product = db.Products.Find(orderLine.ProductId);
            Order order = db.Orders.Find(orderLine.OrderId);
            OrderLineViewModel viewModel = new OrderLineViewModel(product, order);

            return viewModel;
        }

        // GET: OrderLines/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            OrderLine orderLine = db.OrderLines.Find(id);
            if (orderLine == null)
            {
                return HttpNotFound();
            }
            return View(orderLine);
        }

        
        //method to determine whether the requested quantity of product is available
        private (bool isValid, string errorMessage) ValidQuantity(int quantity, int productId) 
        {
            Product product = db.Products.Find(productId);
            int stockLevel = product.StockLevel;

            //return error if user tries to order more than available stock
            if ((stockLevel - quantity) < 0)
            {
                return (false, $"Stock level for product {product.Name} is insufficient. Current stock: {stockLevel}");
            }
            else
            {
                return (true, null);
            }
        }
       

        // POST: OrderLines/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            //find orderline and order by id
            //remove orderline from order and db
            OrderLine orderLine = db.OrderLines.Find(id);
            Order order = db.Orders.Find(orderLine.OrderId);

            order.OrderTotal -= orderLine.LineTotal;

            db.OrderLines.Remove(orderLine);
            db.SaveChanges();
            return RedirectToAction("Details", "Orders", new {id = id});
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
