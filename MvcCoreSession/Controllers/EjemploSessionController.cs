using Microsoft.AspNetCore.Mvc;
using MvcCoreSession.Extensions;
using MvcCoreSession.Helpers;
using MvcCoreSession.Models;

namespace MvcCoreSession.Controllers
{
    public class EjemploSessionController : Controller
    {

        HelperSessionContextAccessor helper;

        public EjemploSessionController(HelperSessionContextAccessor helper)
        {
            this.helper = helper;
        }


        public  IActionResult Index()
        {

            List<Mascota> mascotas = this.helper.GetMascotasSession();
            return View(mascotas);
        }


        public IActionResult SessionSimple(string accion)
        {

            if(accion != null)
            {
                if(accion.ToLower() == "almacenar")
                {

                    //Guardar datos en session
                    HttpContext.Session.SetString("nombre", "Ale");
                    HttpContext.Session.SetString("hora", 
                        DateTime.Now.ToLongTimeString());
                    ViewData["MENSAJE"] = "Datos almacenados en Session";


                }
                else if(accion.ToLower() == "mostrar")
                {

                    //Recuperamos los datos de Session
                    ViewData["NOMBRE"] = HttpContext.Session.GetString("nombre");
                    ViewData["HORA"] = HttpContext.Session.GetString("hora");

                }
            }
            return View();
        }

        public IActionResult SessionMascotaBytes(string accion)
        {

            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    Mascota mascota = new Mascota();
                    mascota.Nombre = "Nube";
                    mascota.Raza = "Terrier";
                    mascota.Edad = 15;

                    byte[] data = HelperBinarySession.ObjectToByte(mascota);

                    HttpContext.Session.Set("MASCOTA", data);
                    ViewData["MENSAJE"] = "Mascota almacenada en Session";
                }
                else if (accion.ToLower() == "mostrar")
                {
                    byte[] data = HttpContext.Session.Get("MASCOTA");
                    Mascota mascota =  (Mascota) HelperBinarySession.ByteToObject(data);

                    ViewData["MASCOTA"] = mascota;
                }
            }
            return View();
        }

        public IActionResult SessionCollectionBytes(string accion)
        {

            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    List<Mascota> mascotas = new List<Mascota>()
                    {
                        new Mascota{Nombre = "A",Raza ="B",Edad=19},
                        new Mascota{Nombre = "B",Raza ="D",Edad=19},
                        new Mascota{Nombre = "E",Raza ="F",Edad=19},
                        new Mascota{Nombre = "G",Raza ="H",Edad=19},
                    };

                    byte[] data =
                        HelperBinarySession.ObjectToByte(mascotas);
                    HttpContext.Session.Set("MASCOTAS", data);
                    ViewData["MENSAJE"] = "Coleccion almacenada correctamente";
                }
                else if (accion.ToLower() == "mostrar")
                {
                    byte[] data = HttpContext.Session.Get("MASCOTAS");
                    List<Mascota> mascotas = (List<Mascota>)
                        HelperBinarySession.ByteToObject(data);
                    return View(mascotas);
                }
            }
            return View();
        }


        public IActionResult SessionMascotaJson(string accion)
        {

            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    Mascota mascota = new Mascota();
                    mascota.Nombre = "Kora";
                    mascota.Raza = "Terrier";
                    mascota.Edad = 7;

                    string mascotaJson =
                        HelperJsonSession.SerializeObject<Mascota>(mascota);
                    HttpContext.Session.SetString("MASCOTAJSON", mascotaJson);
                    
                    ViewData["MENSAJE"] = "Mascota almacenada en Session";
                }
                else if (accion.ToLower() == "mostrar")
                {

                    string mascotajson = HttpContext.Session.GetString("MASCOTAJSON");

                    Mascota mascota =
                        HelperJsonSession.DeserializeObject<Mascota>(mascotajson);

                    ViewData["MASCOTA"] = mascota;
                }
            }
            return View();
        }

        public IActionResult SessionMascotaGeneric(string accion)
        {

            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    Mascota mascota = new Mascota();
                    mascota.Nombre = "nubesina";
                    mascota.Raza = "Terrier";
                    mascota.Edad = 21;

                    HttpContext.Session.SetObjetct("MASCOTAGENERIC", mascota);

                    ViewData["MENSAJE"] = "Mascota almacenada en Session";
                }
                else if (accion.ToLower() == "mostrar")
                {

                    string mascotajson = HttpContext.Session.GetString("MASCOTAJSON");

                    Mascota mascota =
                        HttpContext.Session.GetObject<Mascota>("MASCOTAGENERIC");

                    ViewData["MASCOTAGENERIC"] = mascota;
                }
            }
            return View();
        }


        public IActionResult SessionMascotasCollectionGeneric(string accion)
        {

            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {

                    List<Mascota> mascotas = new List<Mascota>()
                    {
                        new Mascota{Nombre = "A",Raza ="B",Edad=19},
                        new Mascota{Nombre = "B",Raza ="D",Edad=19},
                        new Mascota{Nombre = "E",Raza ="F",Edad=19},
                        new Mascota{Nombre = "G",Raza ="H",Edad=19},
                    };

                    HttpContext.Session.SetObjetct("MASCOTASGENERIC", mascotas);

                    ViewData["MENSAJE"] = "Mascota almacenada en Session";
                }
                else if (accion.ToLower() == "mostrar")
                {

                    string mascotajson = HttpContext.Session.GetString("MASCOTASGENERIC");

                    List<Mascota> mascotasList =
                        HttpContext.Session.GetObject<List<Mascota>>("MASCOTASGENERIC");

                    return View(mascotasList);

                }
            }
            return View();
        }

    }
}
