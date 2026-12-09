using HotelApi.DTOs;
using HotelApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GuestsController : ControllerBase
{
    private readonly IGuestService _guestService;

    public GuestsController(IGuestService guestService)
    {
        _guestService = guestService;
    }

    [HttpGet("/guests")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _guestService.GetAllAsync());
    }

    [HttpGet("/guests/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await _guestService.GetByIdAsync(id));
    }

    [HttpPost("/guests")]
    public async Task<IActionResult> Create(CreateGuestDto dto)
    {
        var guest = await _guestService.CreateAsync(dto);

        return CreatedAtAction(nameof(GetById), new { id = guest.Id }, guest);
    }

    [HttpPut("/guests/{id}")]
    public async Task<IActionResult> Update(int id, UpdateGuestDto dto)
    {
        return Ok(await _guestService.UpdateAsync(id, dto));
    }
    [HttpDelete("/guests/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _guestService.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("/guests/search")]
    public async Task<IActionResult> Search([FromQuery] string? name)
    {
        return Ok(await _guestService.SearchByNameAsync(name));
    }
    [HttpGet("/guests/nationality/{nationality}")]
    public async Task<IActionResult> GetByNationality(string nationality)
    {
        return Ok(await _guestService.GetByNationalityAsync(nationality));
    }
    [HttpPatch("/guests/{id}/vip")]
    public async Task<IActionResult> MarkAsVip(int id)
    {
        return Ok(await _guestService.MarkAsVipAsync(id));
    }
}
