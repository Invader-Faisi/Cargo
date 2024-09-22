using Cargo.DataContext;
using Cargo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace Cargo.Controllers
{
    public class FreightController : Controller
    {
        private readonly DBContext db;

        public FreightController(DBContext database)
        {
            db = database;
        }

        public IActionResult Index(int userId)
        {
            IEnumerable<Shipment> ship = db.Shipments.Include(x => x.Company).Where(x => x.Company != null && x.Company.User_Id == userId);
            return View(ship);
        }

        [HttpGet]
        public IActionResult Profile(int userId)
        {
            var carrier = db.Users.Find(userId);
            if (carrier == null)
            {
                TempData["error"] = "User for Freight Carrier Not Found!!!";
            }
            return View(carrier);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Profile(Company company)
        {
            if (ModelState.IsValid)
            {
                db.Companies.Add(company);
                int result = db.SaveChanges();

                if (result > 0)
                {
                    TempData["success"] = "Freight Carrier User details added successfully";

                }
            }
            else
            {
                var message = string.Join(" | ", ModelState.Values
                                .SelectMany(v => v.Errors)
                                .Select(e => e.ErrorMessage));
                TempData["error"] = message;
            }

            return RedirectToAction("Profile");
        }

        [HttpGet]
        public IActionResult Carrier(int userId)
        {
            var company = db.Companies.FirstOrDefault(x => x.User_Id == userId);

            if (company == null)
            {
                TempData["error"] = "No data of Freight Carrier is Found!!!";
            }
            return View(company);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Carrier(Company company)
        {
            if(ModelState.IsValid)
            {
                if(company.Company_Id != 0) 
                {
                    var updateCompany = await db.Companies.FindAsync(company.Company_Id);
                    if (updateCompany != null)
                    {
                        updateCompany.Company_Name = company.Company_Name;
                        updateCompany.Company_Location = company.Company_Location;
                        updateCompany.User_Id = company.User_Id;

                        db.Update(updateCompany);
                        await db.SaveChangesAsync();
                        TempData["success"] = "Freight Carrier Details Updated successfully.";
                        return RedirectToAction("Carrier", new { userId = company.User_Id }); 
                    }
                }
                else
                {
                    db.Add(company);
                    int result = await db.SaveChangesAsync();

                    if (result > 0)
                    {
                        TempData["success"] = "Freight Carrier Details added successfully.";
                        return RedirectToAction("Carrier", new { userId = company.User_Id });
                    }
                }
                return RedirectToAction("Carrier", new { userId = company.User_Id });

            }
            else
            {

                var message = string.Join(" | ", ModelState.Values
                                .SelectMany(v => v.Errors)
                                .Select(e => e.ErrorMessage));
                TempData["error"] = message;
                return RedirectToAction("Carrier", new { userId = company.User_Id });
            }            
        }

        public IActionResult Status(int userId)
        {
            IEnumerable<Shipment> ship = db.Shipments.Include(x => x.Company).Where(x => x.Company != null && x.Company.User_Id == userId);
            return View(ship);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateShipment(int ship, int user)
        {
            var updateShip = await db.Shipments.FindAsync(ship);
            if (updateShip != null)
            {
                string deliveryDate = Request.Form["deliverydate"];
                string status = Request.Form["status"];

                if (updateShip.Shipment_Id != 0 && string.IsNullOrEmpty(deliveryDate))
                {
                    if (updateShip.Shipment_Status == "Ordered")
                    {
                        updateShip.Shipment_Status = "InTransit";
                    }
                    else if (updateShip.Shipment_Status == "InTransit")
                    {
                        updateShip.Shipment_Status = "Shipping";
                    }
                    else if (updateShip.Shipment_Status == "Shipping")
                    {
                        updateShip.Shipment_Status = "Delivered";
                    }

                    TempData["success"] = "Shipment Status Updated Successfully";
                }
                else if (updateShip.Shipment_Id != 0 && !string.IsNullOrEmpty(deliveryDate))
                {
                    updateShip.Shipment_Status = status;

                    if (DateTime.TryParse(deliveryDate, out DateTime parsedDate))
                    {
                        updateShip.Shipment_Delivery_Date = parsedDate;
                        TempData["success"] = "Shipment Status and Date Updated Successfully";
                    }
                    else
                    {
                        TempData["error"] = "Invalid delivery date format!";
                        return RedirectToAction("Status", new { userId = user });
                    }
                }

                db.Update(updateShip);
                await db.SaveChangesAsync();
                return RedirectToAction("Status", new { userId = user });
            }
            else
            {
                TempData["error"] = "Shipment Not found!!!";
                return RedirectToAction("Index", new { userId = user });
            }
        }

        public IActionResult FeedBacks(int userId)
        {
            IEnumerable<Feedback> feedback = db.Feedbacks
                .Include(s => s.Shipment)
                .ThenInclude(s => s.Company)
                .Where(s => s.Shipment != null && s.Shipment.Company != null && s.Shipment.Company.User_Id == userId)
                .ToList();

            return View(feedback);
        }



    }
}
