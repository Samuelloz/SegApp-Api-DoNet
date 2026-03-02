using LozCorps.Services;
using Microsoft.AspNetCore.Mvc;
using LozCorps.Models;
using LozCorps.DTOs;
using AutoMapper;

namespace LozCorps.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GuardsController : ControllerBase
    {
        private readonly IGuardService _service;
        private readonly AutoMapper.IMapper _mapper;

        public GuardsController(IGuardService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        public ActionResult<List<Guard>> GetAll()
        {
            var guards = _service.GetAllGuards();
            return Ok(_mapper.Map<List<GuardDto>>(guards));
        }

        //Get: /api/guards/{id}
        [HttpGet("{id:int}")]
        public ActionResult<Guard> GetById (int id)
        {
            var guard = _service.GetById(id);

            if (guard == null)
                return NotFound(new { message = $"Guard with id {id} not found" });

            return Ok(_mapper.Map<GuardDto>(guard));
        }

        //POST: /api/guards
        [HttpPost]
        public ActionResult<Guard> Create([FromBody] CreateGuardDto dto)
        {
            // Con [ApiController], si dto invalido, normalmente ni entra aqui.
            // Pero lo dejamos por Claridad:
            var guard = _mapper.Map<Guard>(dto);
            var created = _service.Create(guard);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, _mapper.Map<GuardDto>(created));
        }

        // PUT: /api/guards/id
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] UpdateGuardDto dto)
        {
            var guard = _mapper.Map<Guard>(dto);

            var updated = _service.Update(id, guard);

            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete (int id)
        {
            var deleted = _service.Delete(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
