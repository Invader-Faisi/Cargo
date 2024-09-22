using Cargo.DataContext;
using Cargo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cargo.Controllers
{
    public class AdminController : Controller
    {
        private readonly DBContext db;

        public AdminController(DBContext _db)
        {
            this.db = _db;
        }

        public IActionResult Index()
        {
            ViewBag.total_users = db.Users.Count();
            ViewBag.total_carriers = db.Companies.Count();
            ViewBag.total_shipments = db.Shipments.Count();
            ViewBag.total_feedbacks = db.Feedbacks.Count();
            return View();
        }

        public IActionResult Users()
        {
            IEnumerable<User> users = db.Users.Where(x => x.User_Type != "Admin").ToList();
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddUpdateUser(User user)
        {
            if (ModelState.IsValid)
            {
                if (user.User_Id != 0)
                {
                    var updateUser = await db.Users.FindAsync(user.User_Id);
                    if (updateUser != null)
                    {
                        updateUser.User_Name = user.User_Name;
                        updateUser.User_Email = user.User_Email;
                        updateUser.User_Phone = user.User_Phone;
                        updateUser.User_Address = user.User_Address;
                        updateUser.User_Type = user.User_Type;

                        db.Update(updateUser);
                        await db.SaveChangesAsync();
                        TempData["success"] = "User Updated Successfully";
                    }
                }
                else
                {
                    db.Users.Add(user);
                    int result = await db.SaveChangesAsync();

                    if (result > 0)
                    {
                        TempData["success"] = "User Added Successfully";
                    }
                }
                
            }
            else
            {
                var message = string.Join(" | ", ModelState.Values
                                .SelectMany(v => v.Errors)
                                .Select(e => e.ErrorMessage));
                TempData["error"] = message;
            }

            return RedirectToAction("Users");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            var user = await db.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            db.Users.Remove(user);
            await db.SaveChangesAsync();
            TempData["success"] = "User deleted Successfully";
            return RedirectToAction("Users");
        }

        public IActionResult Carriers()
        {
            IEnumerable<Company> company = db.Companies.Include(x => x.User).ToList();
            return View(company);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCarrier(Company carrier)
        {
            if (ModelState.IsValid)
            {
                if (carrier.Company_Id != 0)
                {
                    var updateCarrier = await db.Companies.FindAsync(carrier.Company_Id);
                    if (updateCarrier != null)
                    {
                        updateCarrier.Company_Name = carrier.Company_Name;
                        updateCarrier.Company_Location = carrier.Company_Location;
                        updateCarrier.Company_Air_Price = carrier.Company_Air_Price;
                        updateCarrier.Company_Ship_Price = carrier.Company_Ship_Price;
                        updateCarrier.Company_Train_Price = carrier.Company_Train_Price;
                        updateCarrier.Company_Approved = carrier.Company_Approved;

                        db.Update(updateCarrier);
                        await db.SaveChangesAsync();
                        TempData["success"] = "Freight Carrier Updated and Status Changed Successfully";
                    }
                }
            }
            else
            {
                var message = string.Join(" | ", ModelState.Values
                                .SelectMany(v => v.Errors)
                                .Select(e => e.ErrorMessage));
                TempData["error"] = message;
            }

            return RedirectToAction("Carriers");
        }

        public IActionResult Shipments()
        {
            IEnumerable<Shipment> ship = db.Shipments.Include(c => c.Company).ThenInclude(u => u.User).ToList();
            return View(ship);
        }

        public IActionResult FeedBacks()
        {
            IEnumerable<Feedback> feedback = db.Feedbacks
                .Include(s => s.Shipment)
                .ThenInclude(c => c.Company)
                .ThenInclude(u => u.User)
                .ToList();

            return View(feedback);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddNotification(Notification message)
        {
            if (ModelState.IsValid)
            {
                db.Notifications.Add(message);
                int result = await db.SaveChangesAsync();

                if (result > 0)
                {
                    TempData["success"] = "Notification sent successfully.";
                }
            }           

            return RedirectToAction("Shipments");
        }
    }
}
