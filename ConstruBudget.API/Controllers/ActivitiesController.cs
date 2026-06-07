using AutoMapper;
using ConstruBudget.API.DTOs.Requests;
using ConstruBudget.API.DTOs.Responses;
using ConstruBudget.Domain.Entities;
using ConstruBudget.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ConstruBudget.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActivitiesController : ControllerBase
{
    private readonly IActivityService _activityService;
    private readonly IMapper _mapper;

    public ActivitiesController(IActivityService activityService, IMapper mapper)
    {
        _activityService = activityService;
        _mapper = mapper;
    }

    /// <summary>Lista todas las actividades con su capítulo (para el dropdown agrupado).</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ActivityResponse>>> GetAll()
    {
        var activities = await _activityService.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<ActivityResponse>>(activities));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ActivityResponse>> GetById(int id)
    {
        var activity = await _activityService.GetByIdAsync(id);
        return Ok(_mapper.Map<ActivityResponse>(activity));
    }

    [HttpPost]
    public async Task<ActionResult<ActivityResponse>> Create(CreateActivityRequest request)
    {
        var activity = await _activityService.CreateAsync(_mapper.Map<Activity>(request));
        return CreatedAtAction(nameof(GetById), new { id = activity.Id },
            _mapper.Map<ActivityResponse>(activity));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ActivityResponse>> Update(int id, UpdateActivityRequest request)
    {
        var activity = await _activityService.UpdateAsync(id, _mapper.Map<Activity>(request));
        return Ok(_mapper.Map<ActivityResponse>(activity));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _activityService.DeleteAsync(id);
        return NoContent();
    }
}
