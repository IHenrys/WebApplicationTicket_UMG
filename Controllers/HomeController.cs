using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplicationTicket_UMG.Controllers
{  // Controlador principal que maneja las vistas del sistema
    public class HomeController : Controller
    {
        // Vista principal - Login
        public ActionResult Index()
        {
            ViewBag.Title = "Login";
            return View();
        }

        // Vista del menu principal
        public ActionResult Menu()
        {
            ViewBag.Title = "Menu Principal";
            return View();
        }

        // Vista de gestion de Tickets
        public ActionResult Tickets()
        {
            ViewBag.Title = "Gestion de Tickets";
            return View();
        }

        // Vista de gestion de Solicitantes
        public ActionResult Solicitantes()
        {
            ViewBag.Title = "Gestion de Solicitantes";
            return View();
        }

        // Vista de gestion de Empleados
        public ActionResult Empleados()
        {
            ViewBag.Title = "Gestion de Empleados";
            return View();
        }

        // Vista de gestion de Usuarios
        public ActionResult Usuarios()
        {
            ViewBag.Title = "Gestion de Usuarios";
            return View();
        }

        // Vista de gestion de Motivos de Atencion
        public ActionResult Motivos()
        {
            ViewBag.Title = "Gestion de Motivos";
            return View();
        }

        // Vista de gestion de Escritorios Virtuales
        public ActionResult Escritorios()
        {
            ViewBag.Title = "Gestion de Escritorios";
            return View();
        }

        // Vista de gestion de Atenciones
        public ActionResult Atenciones()
        {
            ViewBag.Title = "Gestion de Atenciones";
            return View();
        }
        // Vista de reporte de tickets por solicitante
        public ActionResult ReporteTickets()
        {
            ViewBag.Title = "Reporte de Tickets";
            return View();
        }

        // Vista de reporte general de atenciones
        public ActionResult ReporteAtenciones()
        {
            ViewBag.Title = "Reporte de Atenciones";
            return View();
        }
    }
}