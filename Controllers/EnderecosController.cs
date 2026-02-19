using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestePratico.Models;
using TestePratico.Services;

namespace TestePratico.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnderecosController : ControllerBase
    {
        private readonly EnderecoService _service;

        public EnderecosController(EnderecoService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get()
        {

            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var endereco = _service.GetById(id);
            if (endereco == null) return NotFound();
            return Ok(endereco);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Endereco endereco)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var novo = _service.Add(endereco);
            return CreatedAtAction(nameof(Get), new { id = novo.Id }, novo);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Endereco endereco)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _service.Update(id, endereco);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return NoContent();
        }
    }
}
