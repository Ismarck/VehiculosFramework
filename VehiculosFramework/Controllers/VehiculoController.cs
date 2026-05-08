using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VehiculosFramework.Models;

namespace VehiculosFramework.Controllers
{
    public class VehiculoController : Controller
    {
        // GET: Vehiculo
        public ActionResult Index()
        {
            using (VehiculosDBEntities context = new VehiculosDBEntities())
            {
                return View(context.Vehiculoes.ToList());
            }
        }

        // GET: Vehiculo/Details/5
        public ActionResult Details(int id)
        {
            using (VehiculosDBEntities context = new VehiculosDBEntities())
            {
                return View(context.Vehiculoes.Where(v => v.VehiculoID == id).FirstOrDefault());
            }
        }

        // GET: Vehiculo/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Vehiculo/Create
        [HttpPost]
        public ActionResult Create(Vehiculo vehiculo)
        {
            try
            {
                using (VehiculosDBEntities context = new VehiculosDBEntities())
                {
                    context.Vehiculoes.Add(vehiculo);
                    context.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Vehiculo/Edit/5
        public ActionResult Edit(int id)
        {
            using (VehiculosDBEntities context = new VehiculosDBEntities())
            {
                return View(context.Vehiculoes.Where(v => v.VehiculoID == id).FirstOrDefault());
            }
        }

        // POST: Vehiculo/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, Vehiculo vehiculo)
        {
            try
            {
                using (VehiculosDBEntities context = new VehiculosDBEntities())
                {
                    context.Entry(vehiculo).State = System.Data.EntityState.Modified;
                    context.SaveChanges();
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Vehiculo/Delete/5
        public ActionResult Delete(int id)
        {
            using (VehiculosDBEntities context = new VehiculosDBEntities())
            {
                return View(context.Vehiculoes.Where(v => v.VehiculoID == id).FirstOrDefault());
            }
        }

        // POST: Vehiculo/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                using (VehiculosDBEntities context = new VehiculosDBEntities())
                {
                    Vehiculo vehiculo = context.Vehiculoes.Where(v => v.VehiculoID == id).FirstOrDefault();
                    context.Vehiculoes.Remove(vehiculo);
                    context.SaveChanges();
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
