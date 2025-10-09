using Event_Management_API.DTOs;
using Event_Management_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Event_Management_API.DTOs.EventDTOs;

namespace Event_Management_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]

    public class EventsController : ControllerBase
    {
        private readonly IEventService _svc;

        public EventsController(IEventService svc)
        {
            _svc = svc;
        }

        // ============================================
        // POST: Create a new event
        // ============================================
        [HttpPost("AddNewEvent")]

        public async Task<ActionResult<EventReadDto>> Create(
            [FromBody] EventCreateDto dto,
            CancellationToken ct)
        {
            var created = await _svc.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.EventId }, created);
        }

        // ============================================
        // GET: Get all events
        // ============================================
        [HttpGet("GetAllEvents")]
        public async Task<ActionResult<IEnumerable<EventReadDto>>> GetAll(CancellationToken ct)
        {
            var list = await _svc.GetAllAsync();
            return Ok(list);
        }

        // ============================================
        // GET: Get event by ID
        // ============================================
        [HttpGet("GetEventById/{id:int}")]
        public async Task<ActionResult<EventReadDto>> GetById(
            [FromRoute] int id,
            CancellationToken ct)
        {
            var evt = await _svc.GetByIdAsync(id);
            if (evt is null) return NotFound($"Event with ID {id} not found");
            return Ok(evt);
        }

        // ============================================
        // PUT: Update event by ID
        // ============================================
        [HttpPut("UpdateEventById/{id:int}")]
        public async Task<ActionResult<EventReadDto>> Update(
            [FromRoute] int id,
            [FromBody] EventUpdateDto dto,
            CancellationToken ct)
        {
            var updated = await _svc.UpdateAsync(id, dto);
            return Ok(updated);
        }

        // ============================================
        // DELETE: Delete event by ID
        // ============================================
        [HttpDelete("DeleteEventById/{id:int}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int id,
            CancellationToken ct)
        {
            await _svc.DeleteAsync(id);
            return NoContent();
        }
    }
}
