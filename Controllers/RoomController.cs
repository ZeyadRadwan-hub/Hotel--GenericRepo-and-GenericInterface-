using HotelManagementSystem.Models;
using HotelManagementSystem.ViewModels;
using HotelManagementSystem.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagementSystem.Controllers
{
    public class RoomController : Controller
    {
        private readonly IGenericRepo<Room> _roomRepo;
        private readonly IGenericRepo<User> _userRepo;

        public RoomController(IGenericRepo<Room> roomRepo, IGenericRepo<User> userRepo)
        {
            _roomRepo = roomRepo;
            _userRepo = userRepo;
        }

        public IActionResult Index()
        {
            var data = _roomRepo.GetAll();
            return View(data);
        }

        public IActionResult Create()
        {
            var viewModel = new RoomViewModel();
            viewModel.user = _userRepo.GetAll();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(RoomViewModel collection)
        {
            if (collection.RoomNumber == null || string.IsNullOrEmpty(collection.RoomType) || collection.PricePerNight <= 0 || collection.UserId == null)
            {
                ViewBag.ErrorMessage = "All fields are required.";
                collection.user = _userRepo.GetAll();
                return View(collection);
            }

            var room = new Room();
            room.RoomNumber = collection.RoomNumber;
            room.RoomType = collection.RoomType;
            room.PricePerNight = collection.PricePerNight;
            room.Status = collection.Status;
            room.UserId = collection.UserId;

            _roomRepo.Add(room);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var data = _roomRepo.GetById(id);
            if (data == null)
            {
                return NotFound();
            }

            var viewModel = new RoomViewModel();
            viewModel.RoomId = data.RoomId;
            viewModel.RoomNumber = data.RoomNumber;
            viewModel.RoomType = data.RoomType;
            viewModel.PricePerNight = data.PricePerNight;
            viewModel.Status = data.Status;
            viewModel.UserId = data.UserId;
            viewModel.user = _userRepo.GetAll();

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, RoomViewModel collection)
        {
            if (id != collection.RoomId)
            {
                return NotFound();
            }

            if (collection.RoomNumber == null || string.IsNullOrEmpty(collection.RoomType) || collection.PricePerNight <= 0)
            {
                ViewBag.ErrorMessage = "All fields are required.";
                collection.user = _userRepo.GetAll();
                return View(collection);
            }

            var room = new Room();
            room.RoomId = collection.RoomId;
            room.RoomNumber = collection.RoomNumber;
            room.RoomType = collection.RoomType;
            room.PricePerNight = collection.PricePerNight;
            room.Status = collection.Status;
            room.UserId = collection.UserId;

            _roomRepo.Update(room);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var data = _roomRepo.GetById(id);
            if (data == null)
            {
                return NotFound();
            }
            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, Room collection)
        {
            if (id != collection.RoomId)
            {
                return NotFound();
            }
            _roomRepo.Delete(collection);
            return RedirectToAction("Index");
        }
    }
}