using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reaproveita_.Data;

namespace reaproveita_.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HealthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(
                new
                {
                    status = "Online",
                    aplicacao = "Reaproveita+ API",
                    versao = "1.0.0",
                    dataHora = DateTime.UtcNow,
                }
            );
        }

        [HttpGet("database")]
        public async Task<ActionResult> VerificarBanco()
        {
            var conectado = await _context.Database.CanConnectAsync();

            if (!conectado)
            {
                return StatusCode(
                    503,
                    new { status = "Offline", mensagem = "Falha na conexão com o banco de dados." }
                );
            }

            return Ok(
                new { status = "Online", mensagem = "Banco de dados conectado com sucesso." }
            );
        }
    }
}
