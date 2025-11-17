using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SistemaInventario.Models;

namespace SistemaInventario.Controllers
{
    public class AuthController : Controller
    {
        // GET: Auth
        private GestionInventarioEntities db = new GestionInventarioEntities();
        // GET: Auth
        [HttpGet]
        public ActionResult Register()
        {
            // Devuelve la vista Register.cshtml sin datos (solo para llenar)
            return View();
        }

        [HttpPost]
        public ActionResult Register(Usuarios usuario)
        //Cuando enviamos el formulario ASP.NET automáticamente toma esos valores y crea un objeto "Usuarios" con esos mismos datos. Este bloque verifica si esta registrado, sino es enviado de nuevo con los valores guardados de usuarios
        {
            try
            {
                //Verificar si el DNI ya está registrado
                // FirstOrDefault: Esto busca el primer usuario en la tabla "Usuarios" que tenga el mismo DNI
                var existe = db.Usuarios.FirstOrDefault(u => u.dni == usuario.dni);

                // Si encontró un usuario con el mismo DNI...
                if (existe != null)
                {
                    // Se guarda un mensaje de error para la vista
                    ViewBag.Mensaje = "El usuario ya existe";
                    // Retorna la misma vista con los datos que el usuario escribió

                    return View(usuario);
                }

                // Si no existe, registrar el usuario usando el procedimiento almacenado
                db.sp_RegistrarUsuario(
                    usuario.dni,
                    usuario.nombre,
                    usuario.telefono,
                    usuario.curso,
                    usuario.email,
                    usuario.password_hash,
                    usuario.rol
                );

                //guardar mensaje de éxito
                ViewBag.Mensaje = "Usuario registrado correctamente.";
                Console.WriteLine("as");

                // Podrías redirigir al login, pero también puedes quedarte en la vista
                return RedirectToAction("Login", "Auth");
            }

            catch (Exception ex)
            {
                // 🧩 D) Si hay algún error (por ejemplo, problema en la DB)
                ViewBag.Mensaje = "Error al registrar: " + ex.Message;
            }

            // Retorna la vista Register nuevamente, mostrando el mensaje en pantalla
            return View();
        }

        public ActionResult Login()
        {
            // Devuelve la vista vacía para llenar
            return View();
        }

        [HttpPost]
        public ActionResult Login(string dni, string contraseña)
        {
            try
            {
                // Llamamos al procedimiento almacenado
                var resultado = db.sp_LoginUsuario(dni, contraseña).FirstOrDefault();

                if (resultado == null)
                {
                    ViewBag.Mensaje = "DNI o contraseña incorrectos.";
                    return View();
                }

                // Guardamos datos en sesión
                Session["UsuarioID"] = resultado.id_usuario;
                Session["UsuarioNombre"] = resultado.nombre;
                Session["UsuarioRol"] = resultado.rol;

                // Redirigimos al Home
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error al iniciar sesión: " + ex.Message;
                return View();
            }
        }

        public ActionResult Logout()
        {
            // Borra toda la información de sesión del usuario
            Session.Clear();           // Limpia todas las variables de sesión
            Session.Abandon();         // Finaliza la sesión actual

            // Opcional: también borra la cookie de sesión si querés
            if (Request.Cookies["ASP.NET_SessionId"] != null)
            {
                var c = new HttpCookie("ASP.NET_SessionId");
                c.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Add(c);
            }

            return RedirectToAction("Login", "Auth");
        }
    }

}