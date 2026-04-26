using MaiMohamedTrialAW2.Models;
using MaiMohamedTrialAW2.Repo;
using MaiMohamedTrialAW2.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MaiMohamedTrialAW2.Controllers
{
    public class VehicleTypeController : Controller
    {
        private readonly IGenRepo<VehicleType> _db;
        private readonly IGenRepo<User> _udb;
        public VehicleTypeController(IGenRepo<VehicleType> db, IGenRepo<User> udb)
        {
            _db = db;
            _udb = udb;
        }
        // GET: VehicleTypeController
        public ActionResult Index()
        {
            VehicleTypeVM VehicleTypeVM = new VehicleTypeVM();
            VehicleTypeVM.Users = _udb.GetAll();
            VehicleTypeVM.VehicleTypes = _db.GetAll();
            return View(VehicleTypeVM);
        }

        // GET: VehicleTypeController/Details/5
        public ActionResult Details(int id)
        {

            return View(_db.GetById(id));
        }

        // GET: VehicleTypeController/Create
        public ActionResult Create()
        {
            VehicleTypeVM VehicleTypeVM = new VehicleTypeVM();
            VehicleTypeVM.Users = _udb.GetAll().Where(e=>e.Role == "Admin").ToList();
            return View(VehicleTypeVM);
        }

        // POST: VehicleTypeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(VehicleType entity)
        {
            if (ModelState.IsValid)
            {
                _db.Add(entity);
                return RedirectToAction("Index");
            }
            throw new Exception("InValid Data");
        }

        // GET: VehicleTypeController/Edit/5
        public ActionResult Edit(int id)
        {
            return View(_db.GetById(id));
        }

        // POST: VehicleTypeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(VehicleType entity)
        {
            if(ModelState.IsValid)
            {_db.Edit(entity);
                return RedirectToAction("Index");
            }
            throw new Exception("InValid Data");
        }

        // GET: VehicleTypeController/Delete/5
        public ActionResult Delete(int id)
        {
            _db.Delete(id);
            return RedirectToAction("Index");
        }

        // POST: VehicleTypeController/Delete/5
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
