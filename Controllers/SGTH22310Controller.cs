using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SGTH.Data;
using SGTH.Models;
using System.Linq;

namespace SGTH.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PacientesController : ControllerBase
    {
        private readonly AppDbContext _context;

        private readonly string[] medicosValidos =
        { "MED-1010", "MED-2020", "MED-3030", "MED-4040", "MED-5050" };

        public PacientesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Paciente paciente)
        {
            if (paciente == null)
                return BadRequest("Datos inválidos");

            if (string.IsNullOrEmpty(paciente.MedicoResponsable) ||
                !medicosValidos.Contains(paciente.MedicoResponsable))
                return Unauthorized("Médico no autorizado");

            if (paciente.NivelGravedad < 1 || paciente.NivelGravedad > 5)
                return BadRequest("Nivel de gravedad inválido");

            var estadosValidos = new[] { "En espera", "Atendido", "Derivado" };
            if (string.IsNullOrEmpty(paciente.Estado) ||
                !estadosValidos.Contains(paciente.Estado))
                return BadRequest("Estado inválido");

            if (paciente.NivelGravedad == 5 && paciente.Estado == "En espera")
            {
                int cantidad = await _context.Pacientes
                    .CountAsync(p => p.NivelGravedad == 5 && p.Estado == "En espera");

                if (cantidad >= 5)
                    return BadRequest("Capacidad máxima alcanzada. Redirección inmediata a otro hospital sugerida");
            }

            var ultimo = await _context.Pacientes
                .OrderByDescending(p => p.IdPaciente)
                .FirstOrDefaultAsync();

            int correlativo = 1;

            if (ultimo != null && !string.IsNullOrEmpty(ultimo.IdPaciente))
            {
                var partes = ultimo.IdPaciente.Split('-');

                if (partes.Length == 3 && int.TryParse(partes[2], out int numero))
                {
                    correlativo = numero + 1;
                }
            }

            paciente.IdPaciente = $"PAC-2026-{correlativo.ToString("D3")}";

            _context.Pacientes.Add(paciente);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = paciente.IdPaciente }, paciente);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Paciente>>> Get()
        {
            var lista = await _context.Pacientes.ToListAsync();

            for (int i = 0; i < lista.Count - 1; i++)
            {
                for (int j = 0; j < lista.Count - i - 1; j++)
                {
                    bool swap = false;

                    if (lista[j].NivelGravedad < lista[j + 1].NivelGravedad)
                        swap = true;

                    if (lista[j].NivelGravedad == lista[j + 1].NivelGravedad)
                    {
                        int num1 = ObtenerCorrelativo(lista[j].IdPaciente);
                        int num2 = ObtenerCorrelativo(lista[j + 1].IdPaciente);

                        if (num1 > num2)
                            swap = true;
                    }

                    if (swap)
                    {
                        var temp = lista[j];
                        lista[j] = lista[j + 1];
                        lista[j + 1] = temp;
                    }
                }
            }

            return Ok(lista);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Paciente>> GetById(string id)
        {
            var paciente = await _context.Pacientes.FindAsync(id);

            if (paciente == null)
                return NotFound();

            return Ok(paciente);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, [FromBody] Paciente paciente)
        {
            if (paciente == null || id != paciente.IdPaciente)
                return BadRequest();

            _context.Entry(paciente).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var paciente = await _context.Pacientes.FindAsync(id);

            if (paciente == null)
                return NotFound();

            _context.Pacientes.Remove(paciente);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private int ObtenerCorrelativo(string id)
        {
            if (string.IsNullOrEmpty(id))
                return int.MaxValue;

            var partes = id.Split('-');

            if (partes.Length == 3 && int.TryParse(partes[2], out int numero))
                return numero;

            return int.MaxValue;
        }
    }
}