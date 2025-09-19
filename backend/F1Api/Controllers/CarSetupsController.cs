using F1Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace F1Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarSetupsController : ControllerBase
{
    private readonly F1Context _context;

    public CarSetupsController(F1Context context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CarSetup>>> GetCarSetups()
    {
        return await _context.CarSetups.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CarSetup>> GetCarSetup(int id)
    {
        var carSetup = await _context.CarSetups.FindAsync(id);

        if (carSetup == null)
        {
            return NotFound();
        }

        return carSetup;
    }

    [HttpPost]
    public async Task<ActionResult<CarSetup>> PostCarSetup(CarSetup carSetup)
    {
        _context.CarSetups.Add(carSetup);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCarSetup), new { id = carSetup.Id }, carSetup);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutCarSetup(int id, CarSetup carSetup)
    {
        if (id != carSetup.Id)
        {
            return BadRequest();
        }

        _context.Entry(carSetup).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CarSetupExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCarSetup(int id)
    {
        var carSetup = await _context.CarSetups.FindAsync(id);
        if (carSetup == null)
        {
            return NotFound();
        }

        _context.CarSetups.Remove(carSetup);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool CarSetupExists(int id)
    {
        return _context.CarSetups.Any(e => e.Id == id);
    }
}