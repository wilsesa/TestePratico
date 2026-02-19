using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestePratico.Models;
using TestePratico.Services;

namespace TestePratico.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContatosController : ControllerBase
    {
        private readonly ContatoService _service;

        public ContatosController(ContatoService service)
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
            var contato = _service.GetById(id);
            if (contato == null) return NotFound();
            return Ok(contato);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Contato contato)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var novo = _service.Add(contato);
            return CreatedAtAction(nameof(Get), new { id = novo.Id }, novo);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Contato contato)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _service.Update(id, contato);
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
