using HotelManagementSystem.Models;
using HotelManagementSystem.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagementSystem.Controllers
{
    public class UserController : Controller
    {
        private readonly IGenericRepo<User> _userRepo;

        public UserController(IGenericRepo<User> userRepo)
        {
            _userRepo = userRepo;
        }

        public IActionResult Index()
        {
            var data = _userRepo.GetAll();
            return View(data);
        }

        public IActionResult Details(int id)
        {
            var data = _userRepo.GetById(id);
            if (data == null)
            {
                return NotFound();
            }
            return View(data);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(User collection)
        {
            if (string.IsNullOrEmpty(collection.UserName) || string.IsNullOrEmpty(collection.Email) || string.IsNullOrEmpty(collection.Password) || string.IsNullOrEmpty(collection.Phone))
            {
                ViewBag.ErrorMessage = "All fields are required.";
                return View(collection);
            }
            _userRepo.Add(collection);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var data = _userRepo.GetById(id);
            if (data == null)
            {
                return NotFound();
            }
            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, User collection)
        {
            if (id != collection.UserId)
            {
                return NotFound();
            }
            if (string.IsNullOrEmpty(collection.UserName) || string.IsNullOrEmpty(collection.Email) || string.IsNullOrEmpty(collection.Password) || string.IsNullOrEmpty(collection.Phone))
            {
                ViewBag.ErrorMessage = "All fields are required.";
                return View(collection);
            }
            _userRepo.Update(collection);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var data = _userRepo.GetById(id);
            if (data == null)
            {
                return NotFound();
            }
            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, User collection)
        {
            if (id != collection.UserId)
            {
                return NotFound();
            }
            _userRepo.Delete(collection);
            return RedirectToAction("Index");
        }
    }
}