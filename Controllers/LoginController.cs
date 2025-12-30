using Helluz.Contexto;
using Helluz.Models;
using Helluz.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;

namespace Laboratorios.Controllers
{
    [AllowAnonymous] // Permite acceso sin autenticación a este controlador
    public class LoginController : Controller
    {
        private readonly MyContext _context;
        private readonly IMemoryCache _cache;
        private readonly PasswordService _passwordService; // ⭐ AGREGADO

        public LoginController(MyContext context, IMemoryCache cache, PasswordService passwordService)
        {
            _context = context;
            _cache = cache;
            _passwordService = passwordService; // ⭐ AGREGADO
        }

        public class LoginIntento
        {
            public int Intentos { get; set; } = 0;
            public DateTime? BloqueadoHasta { get; set; }
        }

        public IActionResult Index()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Administrador"))
                    return RedirectToAction("Index", "Home");

                if (User.IsInRole("Instructor"))
                    return RedirectToAction("Index", "VistaInstructor");

            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // ⭐ Seguridad adicional
        public async Task<IActionResult> Login(string Nombre_usuario, string Contraseña)
        {
            // ✅ Validar entrada
            if (string.IsNullOrWhiteSpace(Nombre_usuario) || string.IsNullOrWhiteSpace(Contraseña))
            {
                ModelState.AddModelError("", "Usuario y contraseña son requeridos.");
                return View("Index");
            }

            if (Nombre_usuario.Length > 50 || Contraseña.Length > 100)
            {
                ModelState.AddModelError("", "Datos inválidos.");
                return View("Index");
            }

            var cacheKey = $"login-{Nombre_usuario}";
            var estado = _cache.Get<LoginIntento>(cacheKey) ?? new LoginIntento();

            // ✅ Verificar bloqueo
            if (estado.BloqueadoHasta.HasValue && estado.BloqueadoHasta > DateTime.Now)
            {
                var restante = estado.BloqueadoHasta.Value - DateTime.Now;
                ModelState.AddModelError("", $"Cuenta temporalmente bloqueada. Espera {restante.Minutes}m {restante.Seconds}s.");
                return View("Index");
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(x => x.NombreUsuario == Nombre_usuario);

            // ✅ CORRECTO: Verificar siempre, mensaje genérico
            bool esValido = usuario != null &&
                            _passwordService.VerifyPassword(Contraseña, usuario.Password ?? "");

            if (!esValido)
            {
                estado.Intentos++;

                if (estado.Intentos >= 3)
                {
                    estado.BloqueadoHasta = DateTime.Now.AddSeconds(45);
                    _cache.Set(cacheKey, estado, estado.BloqueadoHasta.Value);
                    // TODO: Registrar en log el bloqueo
                    ModelState.AddModelError("", "Demasiados intentos fallidos. Cuenta bloqueada temporalmente.");
                }
                else
                {
                    _cache.Set(cacheKey, estado, TimeSpan.FromMinutes(5));
                    ModelState.AddModelError("", "Credenciales incorrectas.");
                }

                return View("Index");
            }

            // ✅ Login exitoso
            _cache.Remove(cacheKey);
            await SetUserCookie(usuario);
            // TODO: Registrar login exitoso en log
            if (usuario.Rol.ToString() == "administrador")
            {
                return RedirectToAction("Index", "Home");
            }

            if (usuario.Rol.ToString() == "instructor")
            {
                return RedirectToAction("Index", "VistaInstructor");
            }

            return RedirectToAction("Index", "Home");
        }

        private async Task SetUserCookie(Usuario usuario)
        {
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, usuario!.NombreUsuario!),
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Role, usuario.Rol.ToString())
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                // ⭐ Configuración importante
                IsPersistent = false, // No recordar sesión al cerrar navegador
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30),
                AllowRefresh = true
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties
            );
        }

        // ⭐ CAMBIOS CRÍTICOS EN LOGOUT
        [HttpPost] // Debe ser POST, no GET
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // Cerrar sesión
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Limpiar sesión
            HttpContext.Session.Clear();

            // ⭐ Headers para prevenir caché
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            return RedirectToAction("Index", "Login");
        }

        // ⭐ Método auxiliar para verificar sesión (opcional)
        [HttpGet]
        public IActionResult CheckSession()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return Ok();
            }
            return Unauthorized();
        }
    }
}