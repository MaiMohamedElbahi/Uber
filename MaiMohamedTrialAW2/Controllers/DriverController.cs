using MaiMohamedTrialAW2.Models;
using MaiMohamedTrialAW2.Repo;
using MaiMohamedTrialAW2.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MaiMohamedTrialAW2.Controllers
{
    public class DriverController : Controller
    {
        private readonly IGenRepo<Driver> _db;
        private readonly IGenRepo<User> _udb;
        public DriverController(IGenRepo<Driver> db, IGenRepo<User> udb)
        {
            _db = db;
            _udb = udb;
        }
        // GET: DriverController
        public ActionResult Index()
        {
            DriverVM driverVM = new DriverVM();
            driverVM.Users = _udb.GetAll();
            driverVM.Drivers = _db.GetAll();
            return View(driverVM);
        }

        // GET: DriverController/Details/5
        public ActionResult Details(int id)
        {

            return View(_db.GetById(id));
        }

        // GET: DriverController/Create
        public ActionResult Create()
        {
            DriverVM driverVM = new DriverVM();
            driverVM.Users = _udb.GetAll().Where(e=>e.Role == "Admin").ToList();
            return View(driverVM);
        }

        // POST: DriverController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Driver entity)
        {
            if (ModelState.IsValid)
            {
                _db.Add(entity);
                return RedirectToAction("Index");
            }
            throw new Exception("InValid Data");
        }

        // GET: DriverController/Edit/5
        public ActionResult Edit(int id)
        {
            return View(_db.GetById(id));
        }

        // POST: DriverController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Driver entity)
        {
            if(ModelState.IsValid)
            {_db.Edit(entity);
                return RedirectToAction("Index");
            }
            throw new Exception("InValid Data");
        }

        // GET: DriverController/Delete/5
        public ActionResult Delete(int id)
        {
            _db.Delete(id);
            return RedirectToAction("Index");
        }

        // POST: DriverController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
