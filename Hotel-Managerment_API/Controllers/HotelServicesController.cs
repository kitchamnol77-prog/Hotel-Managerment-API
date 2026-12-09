using HotelApi.DTOs;
using HotelApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HotelServicesController : ControllerBase
{
    private readonly IHotelServiceService _hotelServiceService;

    public HotelServicesController(IHotelServiceService hotelServiceService)
    {
        _hotelServiceService = hotelServiceService;
    }

    [HttpGet("/hotelService")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _hotelServiceService.GetAllAsync());
    }
    [HttpGet("/hotelService/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await _hotelServiceService.GetByIdAsync(id));
    }
    [HttpPost("/hotelService")]
    public async Task<IActionResult> Create(CreateHotelServiceDto dto)
    {
        var hotelService = await _hotelServiceService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = hotelService.Id }, hotelService);
    }

    [HttpPut("/hotelService/{id}")]
    public async Task<IActionResult> Update(int id, UpdateHotelServiceDto dto)
    {
        return Ok(await _hotelServiceService.UpdateAsync(id, dto));
    }
    [HttpDelete("/hotelService/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _hotelServiceService.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("/hotelService/category/{category}")]
    public async Task<IActionResult> GetByCategory(string category)
    {
        return Ok(await _hotelServiceService.GetByCategoryAsync(category));
    }
    [HttpGet("/hotelService/active")]
    public async Task<IActionResult> GetActive()
    {
       return Ok(await _hotelServiceService.GetActiveSortedByPriceAsync());
    }
}
