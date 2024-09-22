using Cargo.DataContext;
using Cargo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;

namespace Cargo.Controllers
{
    public class CustomerController : Controller
    {
        private readonly DBContext db;

        private readonly ILogger<CustomerController> _logger;

        public CustomerController(ILogger<CustomerController> logger, DBContext database)
        {
            _logger = logger;
            db = database;

        }

        public IActionResult Index()
        {
            IEnumerable<Company> companies = db.Companies.Where(x => x.Company_Approved == true);

            if (!companies.Any())
            {
                ViewData["Companies_Not_Found"] = "No Freight Carrier Company Listed Right Now!!!";
            }

            return View(companies);
        }

        [HttpGet]
        [Route("Customer/Profile/{userId}")]
        public IActionResult Profile(int userId)
        {
            var customer = db.Users.Find(userId);
            if (customer == null)
            {
                TempData["error"] = "Customer Not Found!!!";
            }
            return View(customer);
        }

        public IActionResult Booking(int companyId, int userId)
        {
            var company = db.Companies.Find(companyId);
            var user = db.Users.Find(userId);

            ViewBag.Company_Id = companyId;
            ViewBag.Company_Name = company?.Company_Name;
            ViewBag.Company_Air_Price = company?.Company_Air_Price;
            ViewBag.Company_Ship_Price = company?.Company_Ship_Price;
            ViewBag.Company_Train_Price = company?.Company_Train_Price;

            ViewBag.User_Id = userId;
            ViewBag.username = user?.User_Name;
            ViewBag.useremail = user?.User_Email;
            ViewBag.userphone = user?.User_Phone;
            ViewBag.useraddress = user?.User_Address;

            if (company == null)
            {
                ViewData["error"] = "Freight Carrier Company Not Found";
            }
            return View();
        }

        
        [HttpPost]
        [Route("Customer/AddBooking")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBooking(Shipment ship)
        {
            var company = db.Companies.Find(ship.Company_Id);
            if (company == null)
            {
                TempData["error"] = "Company Not Found for booking!!!";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                ship.Shipment_Traking = GenerateTrackingID(ship.Customer_Id);
                db.Shipments.Add(ship);
                int result = await db.SaveChangesAsync();

                if (result > 0)
                {
                    TempData["success"] = "Shipment Booked Successfully";
                }           
                
            }
            else
            {
                var message = string.Join(" | ", ModelState.Values
                                .SelectMany(v => v.Errors)
                                .Select(e => e.ErrorMessage));
                TempData["error"] = message;
            }

            return RedirectToAction("Shipments", new {userId = ship.Customer_Id});
            
        }

        public IActionResult Shipments(int userId)
        {
            IEnumerable<Shipment> bookings = db.Shipments.Include(c => c.Company).Where(x => x.Customer_Id == userId).ToList();
            return View(bookings);
        }

        public IActionResult Tracking()
        {
            return View();   
        }

        [HttpPost]
        [Route("Customer/SearchShipment")]
        [ValidateAntiForgeryToken]
        public IActionResult SearchShipment(string search)
        {
            var ship = db.Shipments.Where(x => x.Shipment_Traking == search).FirstOrDefault();
            if (ship == null)
            {
                TempData["error"] = "No Booking against Tracking ID";
                return RedirectToAction("Tracking");
            }

            TempData["OrderDate"] = ship.Shipment_Pickup_Date.ToString("yyyy-MM-dd HH:mm:ss");            
            TempData["Tracking"] = ship.Shipment_Traking;
            TempData["Origin"] = ship.Shipment_Origin;
            TempData["Destination"] = ship.Shipment_Destination;
            TempData["Delivery"] = ship.Shipment_Delivery_Date;
            TempData["Payment"] = ship.Shipment_Payment;
            TempData["Status"] = ship.Shipment_Status;



            return RedirectToAction("Tracking");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FeedBack(Feedback feed)
        {
            if (ModelState.IsValid)
            {
                var ship = await db.Shipments.FindAsync(feed.Shipment_Id);
                if (ship == null)
                {
                    TempData["error"] = "Shipment not found!!!";
                    return RedirectToAction("Shipments", new { userId = feed.Customer_Id });
                }

                db.Feedbacks.Add(feed);
                int result = await db.SaveChangesAsync();

                if (result > 0)
                {
                    TempData["success"] = "Feedback Added Successfully";
                }

            }
            else
            {
                var message = string.Join(" | ", ModelState.Values
                                .SelectMany(v => v.Errors)
                                .Select(e => e.ErrorMessage));
                TempData["error"] = message;
            }

            return RedirectToAction("Shipments", new { userId = feed.Customer_Id });

        }

        private string GenerateTrackingID(int userid)
        {
            string prefix = "OCMS"; 
            string userID = userid.ToString();
            string datePart = DateTime.Now.ToString("MMdd"); 
            string randomPart = new Random().Next(1000, 9999).ToString(); 
            return $"{prefix}-{userID}-{datePart}-{randomPart}";
        }

    }
}
