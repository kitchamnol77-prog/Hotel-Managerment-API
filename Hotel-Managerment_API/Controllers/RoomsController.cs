using HotelApi.DTOs;
using HotelApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _roomService;

    public RoomsController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    [HttpGet("/room")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _roomService.GetAllAsync());
    }

    [HttpGet("/room/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
      return  Ok(await _roomService.GetByIdAsync(id));
    }
    [HttpPost("/room")]
    public async Task<IActionResult> Create(CreateRoomDto dto)
    {
        var room = await _roomService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("/room/{id}")]
    public async Task<IActionResult> Update(int id, UpdateRoomDto dto)
    {
       return Ok(await _roomService.UpdateAsync(id, dto));
    }
    [HttpDelete("/room/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _roomService.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("/room/available")]
    public async Task<IActionResult> GetAvailable([FromQuery] int guests)
    {
      return  Ok(await _roomService.GetAvailableAsync(guests));
    }

    [HttpGet("/room/type/{roomType}")]
    public async Task<IActionResult> GetByType(string roomType)
    {
        return Ok(await _roomService.GetByTypeAsync(roomType));
    }
    [HttpPatch("/room/{id}/status")]
    public async Task<IActionResult> ChangeStatus(int id, UpdateRoomStatusDto dto)
    {
      return Ok(await _roomService.ChangeStatusAsync(id, dto.Status));
    }
    [HttpGet("/room/summary")]
    public async Task<IActionResult> GetSummary()
    {
        return Ok(await _roomService.GetStatusSummaryAsync());
    }
}
