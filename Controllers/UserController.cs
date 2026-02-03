//using Microsoft.AspNetCore.Mvc;
//using OnlineElectionSystem.Models;
//using OnlineElectionSystem.Models.Repositories;

//namespace OnlineElectionSystem.Controllers
//{
//    public class UserController : Controller
//    {
//        private readonly UserRepository userRepository = new UserRepository();

//        public IActionResult InsertUser()
//        {
//            return View();
//        }

//        //[HttpPost]
//        //public IActionResult InsertUser(User user)
//        //{
//        //    userRepository.InsertUser(user);
//        //    return RedirectToAction("UserList");
//        //}


//        [HttpPost]
//        public IActionResult InsertUser(User user)
//        {
//            try
//            {
//                if (ModelState.IsValid)
//                {
//                    userRepository.InsertUser(user);
//                    return RedirectToAction("UserList");
//                }
//            }
//            catch (ArgumentException ex)
//            {
//                ViewData["ErrorMessage"] = ex.Message;
//            }

//            return View(user);
//        }

//        //[HttpPost]
//        //public IActionResult UpdateUser(User user)
//        //{
//        //    try
//        //    {
//        //        if (ModelState.IsValid)
//        //        {
//        //            userRepository.UpdateUser(user);
//        //            return RedirectToAction("UserList");
//        //        }
//        //    }
//        //    catch (ArgumentException ex)
//        //    {
//        //        ViewData["ErrorMessage"] = ex.Message;
//        //    }

//        //    return View(user);
//        //}



//        //public IActionResult UpdateUser(int id)
//        //{
//        //    User user = userRepository.GetUserById(id);

//        //    if (user == null)
//        //    {
//        //        return NotFound(); 
//        //    }
//        //    if (user.Role != "Admin" && user.Role != "Voter")
//        //    {
//        //        user.Role = "Admin"; 
//        //    }

//        //    return View(user); 
//        //}



//        public IActionResult UpdateUser(int? userId)
//        {
//            if (userId.HasValue)
//            {
//                User user = userRepository.GetUserById(userId.Value);

//                if (user != null)
//                {
//                    return View(user); // Pass user data to the view
//                }

//                ViewData["Message"] = "No user found with the specified ID.";
//            }

//            return View(new User()); // Return an empty User model if no ID is provided or found
//        }

//        [HttpPost]
//        public IActionResult UpdateUser(User user)
//        {
//            try
//            {
//                if (ModelState.IsValid)
//                {
//                    userRepository.UpdateUser(user);
//                    return RedirectToAction("UserList");
//                }
//            }
//            catch (ArgumentException ex)
//            {
//                ViewData["ErrorMessage"] = ex.Message;
//            }

//            return View(user);
//        }
//        public IActionResult UserList()
//        {
//            var users = userRepository.GetAllUsers();
//            return View(users);
//        }

//        [HttpGet]
//        public IActionResult GetUser()
//        {
//            return View();
//        }

//        [HttpPost]
//        public IActionResult GetUser(int userId)
//        {
//            User user = userRepository.GetUserById(userId);

//            if (user != null)
//            {
//                return View(user);
//            }

//            ViewData["Message"] = "No user found with the specified ID.";
//            return View(null);
//        }

//        public IActionResult DeleteUser(int id)
//        {
//            userRepository.DeleteUser(id);
//            return RedirectToAction("UserList");
//        }

//    }
//}

using Microsoft.AspNetCore.Mvc;
using OnlineElectionSystem.Models;
using OnlineElectionSystem.DataAccess.Interfaces;
using OnlineElectionSystem.EventManagement.Interfaces;
using System;
using OnlineElectionSystem.EventManagement;
using Microsoft.Identity.Client;

namespace OnlineElectionSystem.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserRepository _userRepository;
        private readonly IEventManager _eventManager;
        private readonly IUserEventHandler _userEventHandler;

        public UserController(IUserRepository userRepository, IEventManager eventManager, IUserEventHandler userEventHandler)
        {
            _userRepository = userRepository;
            _eventManager = eventManager;
            _userEventHandler = userEventHandler;

            // Subscribing to user-related events
            
        }

        [HttpGet]
        public IActionResult InsertUser()
        {
            return View();
        }

        [HttpPost]
        public IActionResult InsertUser(User user)
        {

            try
            {
                if (ModelState.IsValid)
                {
                    if (Convert.ToInt32(((DateTime.UtcNow - user.DOB).TotalDays)/365) < 18)
                    {
                        ModelState.AddModelError(string.Empty, "User's age must be >= 18");
                        return View();
                    }
                   
                    _eventManager.Subscribe("UserRegistered", new Action<User>(_userEventHandler.OnUserRegistered));
                    // Triggering user registration event
                    _eventManager.TriggerEvent("UserRegistered", user);

                    TempData["Message"] = "User successfully registered.";
                    return RedirectToAction("UserList");
                }
            }
            catch (ArgumentException ex)
            {
                ViewData["ErrorMessage"] = ex.Message;
            }

            return View(user);
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            bool check = _userRepository.ValidateUser(email, password);
            var user  = _userRepository.GetUserByEmail(email);
            if(check==false)
            {
                TempData["error"] = "Login unsuccessfull";
                return View();
            }
            HttpContext.Session.SetInt32("UserId", user.UserId);
            
            return RedirectToAction("CastVoteForm", "Vote");
        }
        [HttpGet]
        public IActionResult Logout()
        {
            if(HttpContext.Session.Keys.Contains("UserId"))
            {
                HttpContext.Session.Remove("UserId");
            }
            return View();
        }

        [HttpGet]
        public IActionResult UpdateUser(int? userId)
        {
            if (userId.HasValue)
            {
                var user = _userRepository.GetUserById(userId.Value);
                if (user != null)
                {
                    return View(user);
                }

                ViewData["Message"] = "No user found with the specified ID.";
            }

            return View(new User());
        }

        [HttpPost]
        public IActionResult UpdateUser(User user)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _userRepository.UpdateUser(user);
                    TempData["Message"] = "User details updated successfully.";
                    return RedirectToAction("UserList");
                }
            }
            catch (ArgumentException ex)
            {
                ViewData["ErrorMessage"] = ex.Message;
            }

            return View(user);
        }

        public IActionResult UserList()
        {
            var users = _userRepository.GetAllUsers();
            return View(users);
        }

        [HttpGet]
        public IActionResult GetUser()
        {
            return View();
        }

        [HttpPost]
        public IActionResult GetUser(int userId)
        {
            var user = _userRepository.GetUserById(userId);
            if (user != null)
            {
                return View(user);
            }

            ViewData["Message"] = "No user found with the specified ID.";
            return View(null);
        }

        public IActionResult DeleteUser(int id)
        {
            try
            {
                _userRepository.DeleteUser(id);
                TempData["Message"] = "User successfully deleted.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the user: " + ex.Message;
            }

            return RedirectToAction("UserList");
        }

        [HttpGet]
        public IActionResult CheckIfAdmin(string email)
        {
            var isAdmin = _userRepository.IsAdmin(email);
            return Content(isAdmin ? "User is an Admin." : "User is not an Admin.");
        }
    }
}
