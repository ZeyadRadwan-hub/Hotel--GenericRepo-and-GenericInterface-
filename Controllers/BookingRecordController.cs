using HotelManagementSystem.Models;
using HotelManagementSystem.ViewModels;
using HotelManagementSystem.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagementSystem.Controllers
{
    public class BookingRecordController : Controller
    {
        private readonly IGenericRepo<BookingRecord> _bookingRepo;
        private readonly IGenericRepo<Room> _roomRepo;
        private readonly IGenericRepo<User> _userRepo;
        private readonly IGenericRepo<ServiceType> _serviceRepo;

        public BookingRecordController(
            IGenericRepo<BookingRecord> bookingRepo,
            IGenericRepo<Room> roomRepo,
            IGenericRepo<User> userRepo,
            IGenericRepo<ServiceType> serviceRepo)
        {
            _bookingRepo = bookingRepo;
            _roomRepo = roomRepo;
            _userRepo = userRepo;
            _serviceRepo = serviceRepo;
        }

        public IActionResult Index()
        {
            var data = _bookingRepo.GetAll();
            return View(data);
        }

        public IActionResult Create()
        {
            var viewModel = new BookingRecordViewModel();
            viewModel.room = _roomRepo.GetAll();
            viewModel.user = _userRepo.GetAll();
            viewModel.serviceType = _serviceRepo.GetAll();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(BookingRecordViewModel collection)
        {
            if (collection.CheckOutDate <= collection.CheckInDate)
            {
                ViewBag.ErrorMessage = "Check-out date must be after Check-in date!";
                collection.room = _roomRepo.GetAll();
                collection.user = _userRepo.GetAll();
                collection.serviceType = _serviceRepo.GetAll();
                return View(collection);
            }

            var booking = new BookingRecord();
            booking.CheckInDate = collection.CheckInDate;
            booking.CheckOutDate = collection.CheckOutDate;
            booking.Notes = collection.Notes;
            booking.RoomId = collection.RoomId;
            booking.UserId = collection.UserId;
            booking.ServiceTypeId = collection.ServiceTypeId;

            _bookingRepo.Add(booking);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var data = _bookingRepo.GetById(id);
            if (data == null)
            {
                return NotFound();
            }
            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, BookingRecord collection)
        {
            if (id != collection.BookingRecordId)
            {
                return NotFound();
            }
            _bookingRepo.Delete(collection);
            return RedirectToAction("Index");
        }
    }
}