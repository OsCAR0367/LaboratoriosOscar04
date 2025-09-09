using Microsoft.AspNetCore.Mvc;
using LaboratoriosOscar04.Models;

namespace LaboratoriosOscar04.Controllers
{
    public class ClienteController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ClienteController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: Cliente
        public IActionResult Index()
        {
            var clientes = _unitOfWork.Clientes.GetAll();
            return View(clientes);
        }

        // GET: Cliente/Details/5
        public IActionResult Details(int id)
        {
            var cliente = _unitOfWork.Clientes.GetById(id);
            if (cliente == null)
            {
                return NotFound();
            }
            return View(cliente);
        }

        // GET: Cliente/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Cliente/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.Clientes.Add(cliente);
                _unitOfWork.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(cliente);
        }

        // GET: Cliente/Edit/5
        public IActionResult Edit(int id)
        {
            var cliente = _unitOfWork.Clientes.GetById(id);
            if (cliente == null)
            {
                return NotFound();
            }
            return View(cliente);
        }

        // POST: Cliente/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Cliente cliente)
        {
            if (id != cliente.Clienteid)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _unitOfWork.Clientes.Update(cliente);
                _unitOfWork.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(cliente);
        }

        // GET: Cliente/Delete/5
        public IActionResult Delete(int id)
        {
            var cliente = _unitOfWork.Clientes.GetById(id);
            if (cliente == null)
            {
                return NotFound();
            }
            return View(cliente);
        }

        // POST: Cliente/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _unitOfWork.Clientes.Delete(id);
            _unitOfWork.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // Método adicional que demuestra operaciones transaccionales complejas
        public IActionResult CrearClienteCompleto(Cliente cliente)
        {
            try
            {
                // Operación transaccional: todas estas operaciones se ejecutan juntas
                _unitOfWork.Clientes.Add(cliente);
                
                // En el futuro, aquí podrías agregar más operaciones:
                // _unitOfWork.Productos.Update(producto);
                // _unitOfWork.Ordenes.Add(orden);
                
                // Si cualquier operación falla, todas se revierten
                _unitOfWork.SaveChanges();
                
                return Ok("Cliente creado con éxito");
            }
            catch (Exception ex)
            {
                // Si algo falla, la transacción se revierte automáticamente
                return BadRequest($"Error al crear cliente: {ex.Message}");
            }
        }

        // Método que demuestra operaciones de solo lectura (no necesitan SaveChanges)
        public IActionResult ObtenerClientes()
        {
            var clientes = _unitOfWork.Clientes.GetAll();
            return Json(clientes);
        }
    }
}
