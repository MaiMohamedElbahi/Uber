using MaiMohamedTrialAW2.Models;
using MaiMohamedTrialAW2.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MaiMohamedTrialAW2.Controllers
{
    public class UserController : Controller
    {
        private readonly IGenRepo<User> _db;
        public UserController(IGenRepo<User> db)
        {
            _db = db;
        }
        // GET: UserController
        public ActionResult Index(string ?email)
        {
            var users = _db.GetAll();
            if(!string.IsNullOrEmpty(email))
            {
                users = users.Where(e => e.Email.Contains(email)).ToList();
            }
            return View(users);
        }

        // GET: UserController/Details/5
        public ActionResult Details(int id)
        {
            return View(_db.GetById(id));
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User entity)
        {
            if (ModelState.IsValid)
            {
                _db.Add(entity);
                return RedirectToAction("Index");
            }
            throw new Exception("InValid Data");
        }

        // GET: UserController/Edit/5
        public ActionResult Edit(int id)
        {
            return View(_db.GetById(id));
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(User entity)
        {
            if(ModelState.IsValid)
            {_db.Edit(entity);
                return RedirectToAction("Index");
            }
            throw new Exception("InValid Data");
        }

        // GET: UserController/Delete/5
        public ActionResult Delete(int id)
        {
            _db.Delete(id);
            return RedirectToAction("Index");
        }

        // POST: UserController/Delete/5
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
