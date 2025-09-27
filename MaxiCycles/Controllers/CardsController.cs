using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using MaxiCycles.Models;

namespace MaxiCycles.Controllers
{
    public class CardsController : Controller
    {
        private MaxiCyclesDbContext db = new MaxiCyclesDbContext();

        // GET: Cards
        public ActionResult Index()
        {
            var cards = db.Cards.Include(c => c.CardType);
            return View(cards.ToList());
        }

        // GET: Cards/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Card card = db.Cards.Find(id);
            if (card == null)
            {
                return HttpNotFound();
            }
            return View(card);
        }

        // Clean up the CardTypes table by removing any records with empty or null values
        //This is necessary now and again because of how card types are generated based on dependency
        public void CleanCardTypes()
        {
            var recordsToRemove = db.CardTypes
                .Where(c => c.CardTypeName == "" || 
                c.CardTypeName == null || 
                c.CardTypeName == "NULL" || 
                c.CardTypeName == string.Empty).ToList();

            //remove all records that are empty or null
            foreach (CardType c in recordsToRemove)
            {
                db.CardTypes.Remove(c);
            }
        }

        // GET: Cards/Create
        public ActionResult Create(int? id, int? cardId)
        {
            if (id == null || cardId == null)
            {
                return HttpNotFound();
            }

            //clean card types quickly
            CleanCardTypes();

            //find card to populate
            Card card = db.Cards.Find(cardId);

            ViewBag.Id = id;

            //create list of card types to choose from
            ViewBag.CardTypeId = new SelectList(db.CardTypes
                .Where(c => c.CardTypeName != "" && c.CardTypeName != null && c.CardTypeName != "NULL")
                , "CardTypeId", "CardTypeName");
            return View(card);
        }

        // POST: Cards/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "CardId,CardHolderName,CardNumber,Cvv2,ExpiryMonth,ExpiryYear,CardTypeId")] Card card, int? id)
        {
            //try catch to handle errors as a result of null values in the card
            try
            {

                if (card == null || id == null)
                {
                    return HttpNotFound();
                }

                //check if the card is valid
                if (ModelState.IsValid && ValidCard(card) && ValidExpiryDate(card.ExpiryMonth, card.ExpiryYear))
                {
                    //find the order to attach the card to
                    Order order = db.Orders.Find(id);
                    db.Entry(order).State = EntityState.Unchanged;

                    Card existingCard = db.Cards.Find(card.CardId);
                    //if the card does not exist, add it to the database
                    if (existingCard == null)
                    {
                        db.Cards.Add(card);
                    }
                    else //else, update the card
                    {
                        db.Entry(existingCard).State = EntityState.Detached; //temporarily detach the card from the context to avoid conflicts

                        existingCard.CardHolderName = card.CardHolderName;
                        existingCard.CardNumber = card.CardNumber;
                        existingCard.Cvv2 = card.Cvv2;
                        existingCard.ExpiryMonth = card.ExpiryMonth;
                        existingCard.ExpiryYear = card.ExpiryYear;
                        existingCard.CardTypeId = card.CardTypeId;

                        db.Cards.Attach(existingCard); //reattach the card to the context
                        db.Entry(existingCard).State = EntityState.Modified;
                    }

                    db.SaveChanges();

                    order.CardId = card.CardId;
                    db.Entry(order).State = EntityState.Modified;
                    db.SaveChanges();

                    return RedirectToAction("SuccessView", "Orders", new { id = id }); //order successful
                }
            }
            catch
            {
                ViewBag.Error = "Invalid Card Details. Please Try Again";

                //clean card types quickly
                CleanCardTypes();

                //once again make list of card types
                ViewBag.CardTypeId = new SelectList(db.CardTypes
                    .Where(c => c.CardTypeName != "" || c.CardTypeName != null || c.CardTypeName != "NULL")
                  , "CardTypeId", "CardTypeName");

                return View(card); 
            }
            //if errors cannot be handled

            ViewBag.Error = "Invalid Card Details. Please Try Again";

            //once again make list of card types
            ViewBag.CardTypeId = new SelectList(db.CardTypes
                .Where(c => c.CardTypeName != "" || c.CardTypeName != null || c.CardTypeName != "NULL")
              , "CardTypeId", "CardTypeName");
            return View(card);
        }
            
        

        public bool ValidCard(Card card)
        {
            // Ensure all fields are filled
            if (card == null || card.CardHolderName == null || card.Cvv2 == null ||card.ExpiryMonth == 0 || card.ExpiryYear == 0) return false;
            //ensure card number is 16 digits and cvv2 is 3 digits
            if (card.CardNumber.Length != 16 || card.Cvv2.Length != 3)
            {
                return false;
            }

            try
            {
                //Ensure both card number and cvv2 have only digits
                Convert.ToInt64(card.CardNumber);
                Convert.ToInt64(card.Cvv2);

                return true;
            }
            catch
            {
                return false;
            }


        }

        public static bool ValidExpiryDate(int expiryMonth, int expiryYear)
        {
            // Ensure expiryMonth is a valid two-digit month (01-12)
            if ( expiryMonth < 1 || expiryMonth > 12)
            {
                return false;
            }

            // Ensure expiryYear is a valid two-digit year
            if (expiryYear < 0 || expiryYear > 99)
            {
                return false;
            }

            DateTime currentDate = DateTime.Now;
            int currentFullYear = currentDate.Year;
            int currentMonth = currentDate.Month;

            // Convert two-digit year to a four-digit year
            int expiryFullYear = 2000 + expiryYear;
            if (expiryFullYear < currentFullYear)
            {
                return false;
            }

            // Check if the expiry date is in the past
            if (expiryFullYear < currentFullYear)
            {
                return false;
            }
            else if (expiryFullYear == currentFullYear && expiryMonth < currentMonth)
            {
                return false;
            }

            // If none of these conditions are met, the expiry date is considered valid
            return true;
        }

        // GET: Cards/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Card card = db.Cards.Find(id);
            if (card == null)
            {
                return HttpNotFound();
            }
            //create list of card types to choose from
            ViewBag.CardTypeId = new SelectList(db.CardTypes, "CardTypeId", "CardTypeName", card.CardTypeId);
            return View(card);
        }

        // POST: Cards/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CardId,CardHolderName,CardNumber,Cvv2,ExpiryMonth,ExpiryYear,CardTypeId")] Card card)
        {
            if (ModelState.IsValid)
            {
                db.Entry(card).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            //if invalid, create list of card types to choose from
            ViewBag.CardTypeId = new SelectList(db.CardTypes, "CardTypeId", "CardTypeName", card.CardTypeId);
            return View(card);
        }

        // GET: Cards/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Card card = db.Cards.Find(id);
            if (card == null)
            {
                return HttpNotFound();
            }
            return View(card);
        }

        // POST: Cards/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            //find card by id and remove it
            Card card = db.Cards.Find(id);
            db.Cards.Remove(card);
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
