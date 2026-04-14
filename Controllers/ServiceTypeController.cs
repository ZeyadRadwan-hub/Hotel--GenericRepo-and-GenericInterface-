using HotelManagementSystem.Models;
using HotelManagementSystem.ViewModels;
using HotelManagementSystem.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagementSystem.Controllers
{
    public class ServiceTypeController : Controller
    {
        private readonly IGenericRepo<ServiceType> _serviceRepo;
        private readonly IGenericRepo<User> _userRepo;

        public ServiceTypeController(IGenericRepo<ServiceType> serviceRepo, IGenericRepo<User> userRepo)
        {
            _serviceRepo = serviceRepo;
            _userRepo = userRepo;
        }

        public IActionResult Index()
        {
            var data = _serviceRepo.GetAll();
            return View(data);
        }

        public IActionResult Create()
        {
            var viewModel = new ServiceTypeViewModel();
            viewModel.user = _userRepo.GetAll();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ServiceTypeViewModel collection)
        {
            if (string.IsNullOrEmpty(collection.ServiceName) || collection.Price <= 0 || collection.UserId == 0)
            {
                ViewBag.ErrorMessage = "All fields are required.";
                collection.user = _userRepo.GetAll();
                return View(collection);
            }

            var service = new ServiceType();
            service.ServiceName = collection.ServiceName;
            service.Price = collection.Price;
            service.UserId = collection.UserId;

            _serviceRepo.Add(service);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var data = _serviceRepo.GetById(id);
            if (data == null)
            {
                return NotFound();
            }

            var viewModel = new ServiceTypeViewModel();
            viewModel.ServiceTypeId = data.ServiceTypeId;
            viewModel.ServiceName = data.ServiceName;
            viewModel.Price = data.Price;
            viewModel.UserId = data.UserId;
            viewModel.user = _userRepo.GetAll();

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, ServiceTypeViewModel collection)
        {
            if (id != collection.ServiceTypeId)
            {
                return NotFound();
            }

            if (string.IsNullOrEmpty(collection.ServiceName) || collection.Price <= 0)
            {
                ViewBag.ErrorMessage = "All fields are required.";
                collection.user = _userRepo.GetAll();
                return View(collection);
            }

            var service = new ServiceType();
            service.ServiceTypeId = collection.ServiceTypeId;
            service.ServiceName = collection.ServiceName;
            service.Price = collection.Price;
            service.UserId = collection.UserId;

            _serviceRepo.Update(service);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var data = _serviceRepo.GetById(id);
            if (data == null)
            {
                return NotFound();
            }
            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, ServiceType collection)
        {
            if (id != collection.ServiceTypeId)
            {
                return NotFound();
            }
            _serviceRepo.Delete(collection);
            return RedirectToAction("Index");
        }
    }
}