using MaiMohamedTrialAW2.Models;
using MaiMohamedTrialAW2.Repo;
using MaiMohamedTrialAW2.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MaiMohamedTrialAW2.Controllers
{
    public class RideController : Controller
    {
        private readonly IGenRepo<Ride> _db;
        private readonly IGenRepo<User> _udb;
        private readonly IGenRepo<VehicleType> _vdb;
        private readonly IGenRepo<Driver> _ddb;
        public RideController(IGenRepo<Ride> db, IGenRepo<User> udb, IGenRepo<VehicleType> vdb, IGenRepo<Driver> ddb)
        {
            _db = db;
            _udb = udb;
            _ddb = ddb;
            _vdb = vdb;
        }
        // GET: RideController
        public ActionResult Index()
        {
            RideVM RideVM = new RideVM();
            RideVM.Users = _udb.GetAll();
            RideVM.Rides = _db.GetAll();
            RideVM.Drivers = _ddb.GetAll();
            RideVM.VehicleTypes = _vdb.GetAll();
            return View(RideVM);
        }

        // GET: RideController/Details/5
        public ActionResult Details(int id)
        {

            return View(_db.GetById(id));
        }

        // GET: RideController/Create
        public ActionResult Create()
        {
            RideVM RideVM = new RideVM();
            RideVM.Users = _udb.GetAll().Where(e=>e.Role == "Customer").ToList();
            RideVM.Rides = _db.GetAll();
            RideVM.Drivers = _ddb.GetAll();
            RideVM.VehicleTypes = _vdb.GetAll();
            return View(RideVM);
        }

        // POST: RideController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Ride entity)
        {
            entity.Status = "OnGoing";
            //if (ModelState.IsValid) {
            
                if(_ddb.GetAll().Where(e => e.DriverId == entity.DriverId).FirstOrDefault().Status == "Busy")
                {
                    throw new Exception("Driver is Busy");
                }
              var driver=  _ddb.GetAll().Where(e => e.DriverId == entity.DriverId).FirstOrDefault();
                driver.Status = "Busy";
                _ddb.Save();
                
                _db.Add(entity);
                return RedirectToAction("Index");
         //   }
            throw new Exception("InValid data");

        }

        // GET: RideController/Edit/5
        public ActionResult Edit(int id)
        {
            return View(_db.GetById(id));
        }

        // POST: RideController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Ride entity)
        {
            if(ModelState.IsValid)
            {_db.Edit(entity);
                return RedirectToAction("Index");
            }
            throw new Exception("InValid Data");
        }

        // GET: RideController/Delete/5
        public ActionResult Delete(int id)
        {
            _db.Delete(id);
            return RedirectToAction("Index");
        }

        // POST: RideController/Delete/5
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
