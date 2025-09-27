using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using MaxiCycles.Models;
using MaxiCycles.Models.ViewModels;
using Microsoft.AspNet.Identity;
using System.Net.Mail;
using PaymentTesting.Models;
using PayPal.Api;
using Order = MaxiCycles.Models.Order;

namespace MaxiCycles.Controllers
{
    public class OrdersController : Controller
    {
        private MaxiCyclesDbContext db = new MaxiCyclesDbContext();

        // GET: Orders
        public ActionResult Index()
        {
            
            return View();
        }

        public ActionResult MyOrderDetails(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //find order by id and include card details

            Order order = db.Orders
            .Include(o => o.Card)
            .FirstOrDefault(o => o.OrderId == id);

            int orderCardId = order.CardId;

            //find card details by id included in order
            order.Card = db.Cards.Include(c => c.CardType)
                .FirstOrDefault(c => c.CardId == (orderCardId-2));

            //find card type by id included in card
            order.Card.CardType = db.CardTypes.Find(order.Card.CardTypeId);
                

            var orderLines = db.OrderLines
                .Where(p => p.OrderId == id)
                .ToList();

            order.OrderLines = orderLines;



            db.SaveChanges();

            if (order == null)
            {
                return HttpNotFound();
            }
            return View(order);
        }

        public static bool ValidDate(DateTime orderDate)
        {
            // Get the current date and time
            DateTime now = DateTime.Now;

            // Calculate the time difference
            TimeSpan timeDifference = now - orderDate;

            // Check if the difference is less than 24 hours
            return timeDifference.TotalHours < 24;
        }

        public ActionResult MyOrders()
        {
            string username = User.Identity.GetUserName();
            //retrieve orders that belong to the logged in user
            var MyOrders = db.Orders.Where(o => o.Member.UserName == username).ToList();


            foreach (var o in MyOrders)
            {
                //order can only be cancelled if standard delivery and order was placed within the last 24 hours
                bool result = ValidDate(o.OrderDate);
                if( o.DeliveryType != DeliveryType.NextDay && result == true && o.OrderStatus != OrderStatus.Cancelled)
                {
                    o.Cancellable = true;
                }
            }

            return View(MyOrders);
        }

        // GET: Orders/Details/5
        public ActionResult Details(int? id)
        {
            //display user's current basket

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            //find order by id and populate orderlines list

            Order order = db.Orders.Find(id);

            
            var orderLines = db.OrderLines
                .Where(p => p.OrderId == id)
                .ToList();

            order.OrderLines = orderLines;

            

            db.SaveChanges();

            if (order == null)
            {
                return HttpNotFound();
            }
            return View(order);
        }

        [HttpGet]
        public ActionResult Checkout(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            Order currentOrder = db.Orders.Find(id);
            
            //construct view model with order
            CreateOrderViewModel model = new CreateOrderViewModel(currentOrder);
            
            
            //iterates through options in enum and stores them in list
            var enumData = from DeliveryType e in Enum.GetValues(typeof(DeliveryType))
                           select new SelectListItem
                           {
                               Text = e.ToString(),
                               Value = e.ToString()
                           };

            //Puts the list of Delivery Options in the ViewBag
            ViewBag.DeliveryList = new SelectList(enumData, "Value", "Text", model.DeliveryType.ToString());

            return View(model);
        }

        [HttpPost]
        public ActionResult Checkout(Order order)
        {
            if (ModelState.IsValid)
            {
                 Order existingOrder = db.Orders.Find(order.OrderId);
                 
                 //update order details
                 if (existingOrder != null)
                 {
                    existingOrder.DeliveryType = order.DeliveryType;
                    existingOrder.Address1 = order.Address1;
                    existingOrder.Address2 = order.Address2;
                    existingOrder.PostCode = order.PostCode;
                    existingOrder.DeliveryDate = order.DeliveryDate;
                    existingOrder.OrderTotal = order.OrderTotal;

                    //add surcharge for next day delivery
                    if (existingOrder.DeliveryType == DeliveryType.NextDay)
                    {
                        existingOrder.OrderTotal += 10;
                        existingOrder.DeliveryDate = DateTime.Now.AddDays(1);
                    }

                    db.SaveChanges();
                    return RedirectToAction("PaymentPortal", new { id = order.OrderId });
                }

                else
                {
                    return HttpNotFound();
                }

                 
                
            }

            CreateOrderViewModel model = new CreateOrderViewModel(order);

            //iterates through options in enum and stores them in list
            var enumData = from DeliveryType e in Enum.GetValues(typeof(DeliveryType))
                           select new SelectListItem
                           {
                               Text = e.ToString(),
                               Value = e.ToString()
                           };

            //Puts the list of Delivery Options in the ViewBag
            ViewBag.DeliveryList = new SelectList(enumData, "Value", "Text", model.DeliveryType.ToString());

            return View(model);
        }
        

        // POST: Orders/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "OrderId,OrderDate,DateCancelled,OrderTotal,IsPaid,DeliveryType,OrderStatus,UserId")] Order order)
        {
            if (ModelState.IsValid)
            {
                db.Orders.Add(order);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            
            
            return View(order);
        }

        // Portal for users to select payment options
        public ActionResult PaymentPortal(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }
            ViewBag.Id  = id;
            Order order = db.Orders.Find(id);

            ViewBag.CardId = order.CardId;

            return View();
        }

        public ActionResult SuccessView(int? id)
        {
            Order currentOrder = db.Orders.Find(id);

            var UserName = (User.Identity.GetUserName());

            currentOrder.Member = (Member)db.Users.FirstOrDefault(u => u.Email.Equals(UserName));

            currentOrder.OrderStatus = OrderStatus.Placed;
            currentOrder.OrderDate = DateTime.Now;
            currentOrder.IsPaid = true;
            db.SaveChanges();

            //smpt server details
            var smtpClient = new SmtpClient("smtp.freesmtpservers.com")
            {
                Port = 25,
                Credentials = new NetworkCredential("noreply@maxicycles.com", ""),
                UseDefaultCredentials = false,
                

            };
            //This method sends a confirmation email to the logged in user
            
            // Create the email message
            using (MailMessage mailMessage = new System.Net.Mail.MailMessage())
            {
                    
                mailMessage.From = new MailAddress("noreply@maxicycles.com"); //company sender email
                mailMessage.To.Add(User.Identity.GetUserName()); // user email that will receive confirmation
                mailMessage.Subject = "Order Confirmation"; 
                   
                currentOrder.OrderLines = db.OrderLines.Where(m => m.OrderId == currentOrder.OrderId).ToList();

                string body = $@"
                    <html>
                        
                    <body>
                        <h1>Your MaxiCycles Order Has Been Received!</h1>
                        <h2>Your order number is {currentOrder.OrderId}!</h2>
                        <p>Your item(s):</p> <br />
                        <table> 
                        <thead>
                        <tr>
                            <th>Product Name</th>
                            <th>Quantity</th>
                            <th>Price</th>
                            <th>Line Total</th>
                        </tr>
                        </thead>
                        <tbody>
                        
                ";
                mailMessage.IsBodyHtml = true;
                mailMessage.Body = body;

                foreach(OrderLine ol in currentOrder.OrderLines)
                {
                    mailMessage.Body += @"<tr>" + "<td>" + ol.ProductName + "</td>" + "<td>" + ol.Quantity + "</td>" + "<td>" + ol.Price + "</td>" + "<td>" + ol.LineTotal +"</td> </tr>";
                }

                mailMessage.Body += @"</tbody> </table> </body> </html>";

                // email is sent
                smtpClient.Send(mailMessage);
            }

           


            return View();
        }

        public ActionResult PaymentWithPaypal(int? id, string Cancel = null)
        {
            if (id == null)
            {
                Order currentOrder = db.Orders.FirstOrDefault();
                id = currentOrder.OrderId;
            }
            
            //getting the apiContext  
            APIContext apiContext = PaypalConfiguration.GetAPIContext();
            try
            {
                //A resource representing a Payer that funds a payment Payment Method as paypal  
                //Payer Id will be returned when payment proceeds or click to pay  
                string payerId = Request.Params["PayerID"];
                if (string.IsNullOrEmpty(payerId))
                {
                    //this section will be executed first because PayerID doesn't exist  
                    //it is returned by the create function call of the payment class  
                    // Creating a payment  
                    // baseURL is the url on which paypal sendsback the data.  
                    string baseURI = Request.Url.Scheme + "://" + Request.Url.Authority + "/Orders/PaymentWithPayPal?";
                    //here we are generating guid for storing the paymentID received in session  
                    //which will be used in the payment execution  
                    var guid = Convert.ToString((new Random()).Next(100000));
                    //CreatePayment function gives us the payment approval url  
                    //on which payer is redirected for paypal account payment  
                    var createdPayment = this.CreatePayment((int)id, apiContext, baseURI + "guid=" + guid);
                    //get links returned from paypal in response to Create function call  
                    var links = createdPayment.links.GetEnumerator();
                    string paypalRedirectUrl = null;
                    while (links.MoveNext())
                    {
                        Links lnk = links.Current;
                        if (lnk.rel.ToLower().Trim().Equals("approval_url"))
                        {
                            //saving the payapalredirect URL to which user will be redirected for payment  
                            paypalRedirectUrl = lnk.href;
                        }
                    }
                    // saving the paymentID in the key guid  
                    Session.Add(guid, createdPayment.id);
                    return Redirect(paypalRedirectUrl);
                }
                else
                {
                    // This function executes after receving all parameters for the payment  
                    var guid = Request.Params["guid"];
                    var executedPayment = ExecutePayment(apiContext, payerId, Session[guid] as string);
                    //If executed payment failed then we will show payment failure message to user  
                    if (executedPayment.state.ToLower() != "approved")
                    {
                        ViewBag.Title = "Failure";
                        return View("FailureView", new { id = id });
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Title = "Failure";
                ViewBag.Message = ex.Message;
                return View("FailureView", new { id });
            }
            //on successful payment, show success page to user.  
            ViewBag.Title = "Success";
            return RedirectToAction("SuccessView", new { id = id });
        }
        private PayPal.Api.Payment payment;
        private PayPal.Api.Payment ExecutePayment(APIContext apiContext, string payerId, string paymentId)
        {
            var paymentExecution = new PaymentExecution()
            {
                payer_id = payerId
            };
            this.payment = new PayPal.Api.Payment()
            {
                id = paymentId
            };
            return this.payment.Execute(apiContext, paymentExecution);
        }
        private PayPal.Api.Payment CreatePayment(int orderId, APIContext apiContext, string redirectUrl)
        {
            Models.Order orderToPay = db.Orders.Find(orderId);

            //create itemlist and add item objects to it  
            var itemList = new ItemList()
            {
                items = new List<Item>()
            };
            //Adding Item Details like name, currency, price etc  

            List<OrderLine> orderLines = (List<OrderLine>)db.OrderLines.Where(m => m.OrderId == orderId).ToList();

            foreach (var line in orderLines)
            {
                itemList.items.Add(new Item()
                {
                    name = line.ProductName,
                    currency = "GBP",
                    price = Convert.ToString(line.Price),
                    quantity = Convert.ToString(line.Quantity),
                    sku = "sku"
                });
            }

            var payer = new Payer()
            {
                payment_method = "paypal"
            };
            // Configure Redirect Urls here with RedirectUrls object  
            var redirUrls = new RedirectUrls()
            {
                cancel_url = redirectUrl + "&Cancel=true",
                return_url = redirectUrl
            };
            // Adding Tax, shipping and Subtotal details  
            var details = new Details()
            {
                tax = "0",
                shipping = "0",
                subtotal = Convert.ToString(orderToPay.OrderTotal)
            };
            //Final amount with details  
            var amount = new Amount()
            {
                currency = "GBP",
                total = Convert.ToString(orderToPay.OrderTotal), // Total must be equal to sum of tax, shipping and subtotal.  
                details = details
            };
            var transactionList = new List<Transaction>
            {
                // Adding description about the transaction  
                new Transaction()
                {
                    description = "Transaction description",
                    invoice_number = Convert.ToString((new Random()).Next(100000)), //Generate an Invoice No  
                    amount = amount,
                    item_list = itemList
                }
            };
            this.payment = new PayPal.Api.Payment()
            {
                intent = "sale",
                payer = payer,
                transactions = transactionList,
                redirect_urls = redirUrls
            };
            // Create a payment using a APIContext  
            return this.payment.Create(apiContext);
        }

        // GET: Orders/Edit/5
        public ActionResult Edit(OrderLine orderLine)
        {
            
            Order order = db.Orders.Find(orderLine.OrderId);
            if (order == null)
            {
                return HttpNotFound();
            }
            
            return View(order);
        }

        // POST: Orders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "OrderId,OrderDate,DateCancelled,OrderTotal,IsPaid,DeliveryType,OrderStatus,UserId")] Order order)
        {
            if (ModelState.IsValid)
            {
                db.Entry(order).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.UserId = new SelectList(db.Users, "Id", "FirstName", order.UserId);
            
            return View(order);
        }

        public ActionResult ViewOrders()
        {
            string username = User.Identity.GetUserName();

            var orders = db.Orders.Where(o => o.Member.UserName == username);

            TimeSpan difference = new TimeSpan() ;

            foreach (Order o in orders)
            {
                //If order has not been shipped and was placed within the last 24 hours
                difference = DateTime.Now - o.OrderDate;
                if (o.OrderStatus == OrderStatus.Pending || o.OrderStatus == OrderStatus.Placed || (DateTime.Now.Subtract(o.OrderDate).TotalHours < 24))
                {
                    o.Cancellable = true;
                }
            }

            return View(orders);
        }

       
        

        // GET: Orders/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Order order = db.Orders.Find(id);
            if (order == null)
            {
                return HttpNotFound();
            }
            return View(order);
        }

        // POST: Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Order order = db.Orders.Find(id);
            order.Cancellable = false;
            order.OrderStatus = OrderStatus.Cancelled;
            db.SaveChanges();
            return RedirectToAction("MyOrders", "Orders");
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
