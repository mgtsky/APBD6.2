using Microsoft.AspNetCore.Mvc;
using APBD6._2.Models;

namespace APBD6._2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    // GET /api/reservations (with optional filters)
    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> Get(
        [FromQuery] DateTime? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        var query = DataStore.Reservations.AsQueryable();

        if (date.HasValue)
            query = query.Where(r => r.Date.Date == date.Value.Date);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(r => r.Status.ToLower() == status.ToLower());

        if (roomId.HasValue)
            query = query.Where(r => r.RoomId == roomId.Value);

        return Ok(query.ToList());
    }

    // GET /api/reservations/{id}
    [HttpGet("{id}")]
    public ActionResult<Reservation> GetById(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation == null)
            return NotFound();

        return Ok(reservation);
    }

    // POST /api/reservations
    [HttpPost]
    public ActionResult Create([FromBody] Reservation reservation)
    {
        // Validate model (DataAnnotations)
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Check if room exists
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room == null)
            return NotFound("Room does not exist.");

        // Check if room is active
        if (!room.IsActive)
            return Conflict("Room is inactive.");

        // Validate time logic
        if (reservation.EndTime <= reservation.StartTime)
            return BadRequest("EndTime must be later than StartTime.");

        // Check overlapping reservations
        bool overlap = DataStore.Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date.Date == reservation.Date.Date &&
            reservation.StartTime < r.EndTime &&
            reservation.EndTime > r.StartTime
        );

        if (overlap)
            return Conflict("Reservation overlaps with an existing one.");

        // Assign ID
        reservation.Id = DataStore.Reservations.Any()
            ? DataStore.Reservations.Max(r => r.Id) + 1
            : 1;

        DataStore.Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    // PUT /api/reservations/{id}
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Reservation updated)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existing = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (existing == null)
            return NotFound();

        // Validate time
        if (updated.EndTime <= updated.StartTime)
            return BadRequest("EndTime must be later than StartTime.");

        // Check overlap (excluding current reservation)
        bool overlap = DataStore.Reservations.Any(r =>
            r.Id != id &&
            r.RoomId == updated.RoomId &&
            r.Date.Date == updated.Date.Date &&
            updated.StartTime < r.EndTime &&
            updated.EndTime > r.StartTime
        );

        if (overlap)
            return Conflict("Reservation overlaps with an existing one.");

        // Update fields
        existing.RoomId = updated.RoomId;
        existing.OrganizerName = updated.OrganizerName;
        existing.Topic = updated.Topic;
        existing.Date = updated.Date;
        existing.StartTime = updated.StartTime;
        existing.EndTime = updated.EndTime;
        existing.Status = updated.Status;

        return Ok(existing);
    }

    // DELETE /api/reservations/{id}
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation == null)
            return NotFound();

        DataStore.Reservations.Remove(reservation);

        return NoContent();
    }
}