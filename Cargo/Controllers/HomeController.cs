using Cargo.DataContext;
using Cargo.Models;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Plugins;
using System.Diagnostics;

namespace Cargo.Controllers
{
    public class HomeController : Controller
    {
        private readonly DBContext db;


        public HomeController(DBContext database)
        {
            db = database;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registration(User user)
        {
            if (ModelState.IsValid)
            {
                db.Users.Add(user);
                int result = await db.SaveChangesAsync();

                if (result > 0)
                {
                    TempData["success"] = "Registered Successfully. Please Login to Get Started";
                }
            }
            else
            {
                var message = string.Join(" | ", ModelState.Values
                                .SelectMany(v => v.Errors)
                                .Select(e => e.ErrorMessage));
                TempData["error"] = message;
            }

            return RedirectToAction("Index", "Home");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            var login = db.Users.SingleOrDefault(x => x.User_Email == email && x.User_Password == password);
            if (login != null)
            {
                //Getting name and id of customer for session
                string? username = login.User_Name;
                string? usertype = login.User_Type;
                int userid = login.User_Id;

                //setting session
                SetSession(userid, username, usertype);

                if (login.User_Type == "Admin")
                {
                    TempData["success"] = "Happy to see you " + username;
                    return RedirectToAction("Index", "Admin");
                }

                if (login.User_Type == "Freight")
                {
                    TempData["success"] = "Happy to see you " + username;
                    return RedirectToAction("Index", "Freight", new {userId = userid});
                }

                if (login.User_Type == "Customer")
                {
                    TempData["success"] = "Happy to see you " + username;
                    return RedirectToAction("Index", "Customer");
                }           

                TempData["error"] = "Something went wrong with database ";
                return RedirectToAction("Index", "Home");
            }
            else
            {
                TempData["error"] = "Email or Password is wrong!!!";
                return RedirectToAction("Register", "Home");
            }
            
        }

        private void SetSession(int id, string? name, string? usertype)
        {
            if (name != null && usertype != null)
            {
                HttpContext.Session.SetString("userid", id.ToString());
                HttpContext.Session.SetString("username", name);
                HttpContext.Session.SetString("usertype", usertype);
                
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(User user)
        {
            if (ModelState.IsValid)
            {
                var updateUser = await db.Users.FindAsync(user.User_Id);
                if (updateUser != null)
                {
                    updateUser.User_Name = user.User_Name;
                    updateUser.User_Email = user.User_Email;
                    updateUser.User_Phone = user.User_Phone;
                    updateUser.User_Address = user.User_Address;
                    updateUser.User_Password = user.User_Password;

                    db.Update(updateUser);
                    await db.SaveChangesAsync();
                    TempData["success"] = "User Details Updated successfully.";

                    if(updateUser.User_Type == "Customer")
                    {
                        return RedirectToAction("Profile", "Customer", new { userId = user.User_Id });
                    }

                    if (updateUser.User_Type == "Freight")
                    {
                        return RedirectToAction("Profile", "Freight", new { userId = user.User_Id });
                    }
                }
            }
            return BadRequest(ModelState);
        }


        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            foreach (var cookie in Request.Cookies.Keys)

            {
                if (cookie == ".AspNetCore.Session")
                    Response.Cookies.Delete(cookie);
            }

            return RedirectToAction("Index", "Home");
        }
    }
}