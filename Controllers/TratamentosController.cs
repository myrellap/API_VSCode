using API_VSCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_VSCode.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TratamentosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TratamentosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tratamento>>> GetTratamentos()
        {
            return await _context.Tratamentos.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Tratamento>> GetTratamento(int id)
        {
            var tratamento = await _context.Tratamentos.FindAsync(id);

            if (tratamento == null)
            {
                return NotFound();
            }

            return tratamento;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTratamento(int id, Tratamento tratamento)
        {
            if (id != tratamento.Id)
            {
                return BadRequest();
            }

            _context.Entry(tratamento).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TratamentoExists(id))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Tratamento>> PostTratamento(Tratamento tratamento)
        {
            _context.Tratamentos.Add(tratamento);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTratamento), new { id = tratamento.Id }, tratamento);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTratamento(int id)
        {
            var tratamento = await _context.Tratamentos.FindAsync(id);
            if (tratamento == null)
            {
                return NotFound();
            }

            _context.Tratamentos.Remove(tratamento);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TratamentoExists(int id)
        {
            return _context.Tratamentos.Any(e => e.Id == id);
        }
    }
}
