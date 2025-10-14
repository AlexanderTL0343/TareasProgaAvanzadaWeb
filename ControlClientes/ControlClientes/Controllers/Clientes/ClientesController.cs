using ControlClientes.Abstracciones.DataAccess.Usuario;
using ControlClientes.Abstracciones.LogicaNegocio.Usuario;
using ControlClientes.Abstracciones.ModelosDTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ControlClientes.Controllers.Clientes
{
    public class ClientesController : Controller
    {

        private readonly IClienteLN _clienteLN;

        private readonly IClienteDA _clienteDA;

        private readonly ILogger<ClientesController> _logger;


        public ClientesController(ILogger<ClientesController> logger, IClienteLN clienteLN, IClienteDA clienteDA)
        {
            _clienteLN = clienteLN;
            _clienteDA = clienteDA;
            _logger = logger;
        }
        //-------------------------------

        public async Task<IActionResult> ListadoClientes()
        {
            var respuesta = await _clienteLN.ObtenerUsuariosAsync();
            return View(respuesta);
        }

        #region Pendiente

        // GET: ClientesController/Details/115678234
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            // Obtenemos todos los clientes (quemados)
            var clientes = await _clienteLN.ObtenerUsuariosAsync();

            // Buscamos el cliente por cédula
            var cliente = clientes.FirstOrDefault(c => c.Cedula == id);

            if (cliente == null)
                return NotFound();

            return View(cliente);
        }


        // GET: ClientesController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ClientesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClienteDTO cliente)
        {
            if (!ModelState.IsValid)
            {
                // Si el modelo no es válido, regresa la vista con los errores de validación
                return View(cliente);
            }

            var respuesta = await _clienteLN.AgregarClienteAsync(cliente);

            if (respuesta.EsError)
            {
                // Si hay error en la lógica de negocio, muestra el mensaje
                ModelState.AddModelError(string.Empty, respuesta.Mensaje);
                return View(cliente);
            }

            // Si todo está correcto, redirige al listado
            return RedirectToAction(nameof(ListadoClientes));
        }

        //GET: ClientesController/Edit/5
        public async Task<ActionResult> Edit(string cedula)
        {
            var respuesta = await _clienteLN.ObtenerClientePorIdAsync(cedula);
      
            if (respuesta.EsError)
            {
                return NotFound();
            }
            return View(respuesta.Data);
        }

        // POST: ClientesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(string cedula, ClienteDTO clienteDTO)
        {
            if (cedula != clienteDTO.Cedula)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                var respuesta = await _clienteLN.ActualizarClienteAsync(clienteDTO);
                if (!respuesta.EsError)
                {
                    return RedirectToAction(nameof(ListadoClientes));
                }
                ModelState.AddModelError(string.Empty, respuesta.Mensaje);
            }
            return RedirectToAction(nameof(ListadoClientes));
        }

        // GET: ClientesController/Delete/5

        public async Task<ActionResult> Delete(string cedula)
        {
           var respuesta = await _clienteLN.ObtenerClientePorIdAsync(cedula);
            if (respuesta.EsError)
            {
                return NotFound();
            }
            return View(respuesta.Data);
        }

        // POST: ClientesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deletec(string cedula)
        {
            var respuesta = await _clienteLN.EliminarClienteAsync(cedula);
            if (!respuesta.EsError)
            {
                return RedirectToAction(nameof(ListadoClientes));
            }
            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
            return View("Delete",respuesta.Data);

        }
        #endregion
    }
}
