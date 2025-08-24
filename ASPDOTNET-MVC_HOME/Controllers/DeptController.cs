using ASPDOTNET_MVC_HOME.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ASPDOTNET_MVC_HOME.Controllers
{
    public class DeptController : Controller
    {
        // GET: Dept
        public ActionResult Index()
        {
            datalayer dl = new datalayer();
            return View(dl.GetDepts());
        }

        // GET: Dept/Details/5
        public ActionResult Details(int id)
        {
            datalayer dl = new datalayer();
            return View(dl.GetDeptData(id));
        }

        // GET: Dept/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Dept/Create
        [HttpPost]
        public ActionResult Create(Dept dpt)
        {
            try
            {
                datalayer dl = new datalayer();
                dl.CreateDept(dpt);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Dept/Edit/5
        public ActionResult Edit(int id)
        {
            datalayer dl = new datalayer();
            return View(dl.GetDeptData(id));
        }

        // POST: Dept/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, Dept dpt)
        {
            try
            {
                datalayer dl = new datalayer();
                dl.UpdateDept(dpt);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Dept/Delete/5
        public ActionResult Delete(int id)
        {
            datalayer dl = new datalayer();
            return View(dl.GetDeptData(id));
        }

        // POST: Dept/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, Dept dpt)
        {
            try
            {
                datalayer dl = new datalayer();
                dl.DeleteDept(id);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}