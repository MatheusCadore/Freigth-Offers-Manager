using Freigth_Offers_Manager.Api.DTOs.Cliente;
using Freigth_Offers_Manager.Aplication.Services;
using Microsoft.AspNetCore.Mvc;

namespace Freigth_Offers_Manager.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly ClienteService _service;

        public ClientesController(ClienteService service)
        {
            _service = service;
        }

        // GET api/clientes?nome=abc&ativo=true
        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] string? nome,
            [FromQuery] bool? ativo)
        {
            var clientes = await _service.BuscarAsync(nome, ativo);

            return Ok(clientes.Select(c => new
            {
                c.Id,
                c.Nome,
                c.Contato,
                Observacao = c.Observacao,
                c.Ativo
            }));
        }

        // GET api/clientes/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cliente = await _service.BuscarAsync(null, null);
            var result = cliente.FirstOrDefault(c => c.Id == id);

            if (result is null)
                return NotFound();

            return Ok(new
            {
                result.Id,
                result.Nome,
                result.Contato,
                Observacao = result.Observacao,
                result.Ativo
            });
        }

        // POST api/clientes
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateClienteRequest request)
        {
            var id = await _service.CriarAsync(
                request.Nome,
                request.Contato,
                request.Observacao);

            return CreatedAtAction(nameof(GetById), new { id }, null);
        }

        // PUT api/clientes/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] UpdateClienteRequest request)
        {
            await _service.AtualizarAsync(
                id,
                request.Nome,
                request.Contato,
                request.Observacao);

            return NoContent();
        }

        // PATCH api/clientes/5/ativar
        [HttpPatch("{id:int}/ativar")]
        public async Task<IActionResult> Ativar(int id)
        {
            await _service.AtivarAsync(id);
            return NoContent();
        }

        // PATCH api/clientes/5/desativar
        [HttpPatch("{id:int}/desativar")]
        public async Task<IActionResult> Desativar(int id)
        {
            await _service.DesativarAsync(id);
            return NoContent();
        }
    }
}
