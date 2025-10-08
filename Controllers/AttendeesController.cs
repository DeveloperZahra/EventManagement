using Event_Management_API.DTOs;
using Event_Management_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Event_Management_API.DTOs.AttendeeDTOs;

namespace Event_Management_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]

    public class AttendeesController : ControllerBase
    {
        private readonly IAttendeeService _svc;

        public AttendeesController(IAttendeeService svc)
        {
            _svc = svc;
        }

        // ============================================
        // POST: Add a new attendee
        // ============================================
        [HttpPost("AddNewAttendee")]
        public async Task<ActionResult<AttendeeReadDto>> Create(
            [FromBody] AttendeeCreateDto dto,
            CancellationToken ct)
        {
            var created = await _svc.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.AttendeeId }, created);
        }

        // ============================================
        // GET: Get all attendees
        // ============================================
        [HttpGet("GetAllAttendees")]
        public async Task<ActionResult<IEnumerable<AttendeeReadDto>>> GetAll(CancellationToken ct)
        {
            var list = await _svc.GetAllAsync();
            return Ok(list);
        }

        // ============================================
        // GET: Get attendee by ID
        // ============================================
        [HttpGet("GetAttendeeById/{id:int}")]
        public async Task<ActionResult<AttendeeReadDto>> GetById(
            [FromRoute] int id,
            CancellationToken ct)
        {
            var attendee = await _svc.GetByIdAsync(id);
            if (attendee is null) return NotFound($"Attendee with ID {id} not found");
            return Ok(attendee);
        }

        // ============================================
        // PUT: Update attendee by ID
        // ============================================
        [HttpPut("UpdateAttendeeById/{id:int}")]
        public async Task<ActionResult<AttendeeReadDto>> Update(
            [FromRoute] int id,
            [FromBody] AttendeeUpdateDto dto,
            CancellationToken ct)
        {
            var updated = await _svc.UpdateAsync(id, dto);
            return Ok(updated);
        }

        // ============================================
        // DELETE: Delete attendee by ID
        // ============================================
        [HttpDelete("DeleteAttendeeById/{id:int}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int id,
            CancellationToken ct)
        {
            await _svc.DeleteAsync(id);
            return NoContent();
        }
    }
}
