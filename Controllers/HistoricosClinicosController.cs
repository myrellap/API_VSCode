using API_VSCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_VSCode.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HistoricosClinicosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HistoricosClinicosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<HistoricoClinico>>> GetHistoricosClinicos()
        {
            return await _context.HistoricosClinicos.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HistoricoClinico>> GetHistoricoClinico(int id)
        {
            var historicoClinico = await _context.HistoricosClinicos.FindAsync(id);

            if (historicoClinico == null)
            {
                return NotFound();
            }

            return historicoClinico;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutHistoricoClinico(int id, HistoricoClinico historicoClinico)
        {
            if (id != historicoClinico.Id)
            {
                return BadRequest();
            }

            _context.Entry(historicoClinico).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!HistoricoClinicoExists(id))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<HistoricoClinico>> PostHistoricoClinico(HistoricoClinico historicoClinico)
        {
            _context.HistoricosClinicos.Add(historicoClinico);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetHistoricoClinico), new { id = historicoClinico.Id }, historicoClinico);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHistoricoClinico(int id)
        {
            var historicoClinico = await _context.HistoricosClinicos.FindAsync(id);
            if (historicoClinico == null)
            {
                return NotFound();
            }

            _context.HistoricosClinicos.Remove(historicoClinico);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool HistoricoClinicoExists(int id)
        {
            return _context.HistoricosClinicos.Any(e => e.Id == id);
        }
    }
}
