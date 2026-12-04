using actividad_1.Models;
using Microsoft.AspNetCore.Mvc;

namespace actividad_1.Controllers
{
    /// <summary>
    /// Módulo de Gestión de Órdenes de Servicio de TechFix Bolivia.
    /// Los datos viven en memoria (lista estática) para que la actividad
    /// funcione sin configurar una base de datos.
    /// </summary>
    public class OrdenesController : Controller
    {
        // Candado para evitar condiciones de carrera al agregar órdenes.
        private static readonly object _candado = new();

        // Datos de ejemplo precargados (mínimo 4, aquí 5 con estados variados).
        private static readonly List<OrdenServicio> _ordenes = new()
        {
            new OrdenServicio
            {
                Id = 1,
                CodigoOrden = "ORD-001",
                NombreCliente = "María Fernanda Quispe",
                Telefono = "712-34567",
                Equipo = "Laptop",
                MarcaModelo = "Lenovo IdeaPad 3 15ALC",
                ProblemaReportado = "La laptop no enciende. El LED de carga parpadea y el equipo se apaga solo a los pocos minutos de conectarlo.",
                Estado = "Entregado",
                CostoEstimado = 450.00m,
                FechaIngreso = DateTime.Today.AddDays(-12)
            },
            new OrdenServicio
            {
                Id = 2,
                CodigoOrden = "ORD-002",
                NombreCliente = "Juan Carlos Mamani",
                Telefono = "678-90123",
                Equipo = "Celular",
                MarcaModelo = "Samsung Galaxy A54",
                ProblemaReportado = "La pantalla está rota y el táctil no responde en la parte superior del equipo.",
                Estado = "Reparado",
                CostoEstimado = 380.00m,
                FechaIngreso = DateTime.Today.AddDays(-7)
            },
            new OrdenServicio
            {
                Id = 3,
                CodigoOrden = "ORD-003",
                NombreCliente = "Ana Lucía Rojas",
                Telefono = "701-45678",
                Equipo = "TV",
                MarcaModelo = "LG 43\" Smart TV",
                ProblemaReportado = "No enciende la pantalla; se escucha el audio pero la imagen permanece completamente negra.",
                Estado = "En Diagnóstico",
                CostoEstimado = 620.00m,
                FechaIngreso = DateTime.Today.AddDays(-3)
            },
            new OrdenServicio
            {
                Id = 4,
                CodigoOrden = "ORD-004",
                NombreCliente = "Carlos Alberto Vargas",
                Telefono = "694-11223",
                Equipo = "Laptop",
                MarcaModelo = "HP Pavilion 14",
                ProblemaReportado = "Se calienta demasiado y se apaga de forma repentina. El ventilador hace un ruido fuerte y constante.",
                Estado = "En Diagnóstico",
                CostoEstimado = 300.00m,
                FechaIngreso = DateTime.Today.AddDays(-1)
            },
            new OrdenServicio
            {
                Id = 5,
                CodigoOrden = "ORD-005",
                NombreCliente = "Daniela Fernanda Choque",
                Telefono = "720-33445",
                Equipo = "Impresora",
                MarcaModelo = "Epson L3250",
                ProblemaReportado = "No imprime en color y las hojas salen manchadas con tinta en el borde inferior.",
                Estado = "Recibido",
                CostoEstimado = 150.00m,
                FechaIngreso = DateTime.Today
            }
        };

        // Último identificador utilizado para generar el siguiente código.
        private static int _ultimoId = _ordenes.Max(o => o.Id);

        /// <summary>Listado con búsqueda por texto y filtro por estado.</summary>
        public IActionResult Index(string? buscar, string? estado)
        {
            IEnumerable<OrdenServicio> resultado = _ordenes;

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var texto = buscar.Trim();
                resultado = resultado.Where(o =>
                    o.CodigoOrden.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    o.NombreCliente.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    o.Telefono.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    o.Equipo.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    o.MarcaModelo.Contains(texto, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(estado) &&
                OrdenServicio.EstadosDisponibles.Contains(estado))
            {
                resultado = resultado.Where(o => o.Estado == estado);
            }

            // Contadores globales (no dependen del filtro) para el resumen superior.
            ViewBag.Total = _ordenes.Count;
            ViewBag.Activas = _ordenes.Count(o => o.Estado is "Recibido" or "En Diagnóstico");
            ViewBag.EnDiagnostico = _ordenes.Count(o => o.Estado == "En Diagnóstico");
            ViewBag.Entregadas = _ordenes.Count(o => o.Estado == "Entregado");

            // Datos para conservar el filtro en la vista.
            ViewData["Buscar"] = buscar;
            ViewData["EstadoActual"] = estado;

            // Se listan en orden ascendente por número de orden: ORD-001, ORD-002, ...
            var modelo = resultado
                .OrderBy(o => o.Id)
                .ToList();

            return View(modelo);
        }

        /// <summary>Formulario para registrar una nueva orden.</summary>
        public IActionResult Create()
        {
            var nuevaOrden = new OrdenServicio
            {
                CodigoOrden = $"ORD-{(_ultimoId + 1):D3}",
                Estado = "Recibido",
                FechaIngreso = DateTime.Today
            };

            return View(nuevaOrden);
        }

        /// <summary>Guarda la orden si el ModelState es válido.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(OrdenServicio orden)
        {
            if (!ModelState.IsValid)
            {
                // Se conserva un código tentativo para que el formulario mantenga contexto.
                if (string.IsNullOrWhiteSpace(orden.CodigoOrden))
                {
                    orden.CodigoOrden = $"ORD-{(_ultimoId + 1):D3}";
                }

                return View(orden);
            }

            lock (_candado)
            {
                orden.Id = ++_ultimoId;
                orden.CodigoOrden = $"ORD-{orden.Id:D3}";

                if (orden.FechaIngreso == default)
                {
                    orden.FechaIngreso = DateTime.Today;
                }

                // Limpieza básica de espacios en los campos de texto.
                orden.NombreCliente = orden.NombreCliente.Trim();
                orden.Telefono = orden.Telefono.Trim();
                orden.Equipo = orden.Equipo.Trim();
                orden.MarcaModelo = orden.MarcaModelo.Trim();
                orden.ProblemaReportado = orden.ProblemaReportado.Trim();

                _ordenes.Add(orden);
            }

            TempData["Mensaje"] = $"La orden {orden.CodigoOrden} se registró correctamente.";
            TempData["MensajeTipo"] = "success";

            return RedirectToAction(nameof(Details), new { id = orden.Id });
        }

        /// <summary>Ficha técnica completa de la orden seleccionada.</summary>
        public IActionResult Details(int id)
        {
            var orden = _ordenes.FirstOrDefault(o => o.Id == id);

            if (orden is null)
            {
                TempData["Mensaje"] = "La orden solicitada no existe o fue eliminada.";
                TempData["MensajeTipo"] = "danger";
                return RedirectToAction(nameof(Index));
            }

            return View(orden);
        }

        /// <summary>
        /// Actualiza el estado de una orden desde el listado o desde la ficha.
        /// Valida el estado contra la lista permitida y conserva el origen.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ActualizarEstado(int id, string? estado, string? returnUrl)
        {
            if (string.IsNullOrWhiteSpace(estado) ||
                !OrdenServicio.EstadosDisponibles.Contains(estado))
            {
                TempData["Mensaje"] = "Selecciona un estado válido para la orden.";
                TempData["MensajeTipo"] = "danger";
                return Redirigir(returnUrl);
            }

            var orden = _ordenes.FirstOrDefault(o => o.Id == id);

            if (orden is null)
            {
                TempData["Mensaje"] = "La orden indicada no existe o fue eliminada.";
                TempData["MensajeTipo"] = "danger";
                return Redirigir(returnUrl);
            }

            if (orden.Estado == estado)
            {
                TempData["Mensaje"] = $"La orden {orden.CodigoOrden} ya se encuentra en estado «{estado}».";
                TempData["MensajeTipo"] = "info";
                return Redirigir(returnUrl);
            }

            lock (_candado)
            {
                orden.Estado = estado;
            }

            TempData["Mensaje"] = $"La orden {orden.CodigoOrden} se actualizó al estado «{estado}».";
            TempData["MensajeTipo"] = "success";

            return Redirigir(returnUrl);
        }

        /// <summary>Redirige al origen si es una URL local; de lo contrario, al listado.</summary>
        private IActionResult Redirigir(string? returnUrl)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
