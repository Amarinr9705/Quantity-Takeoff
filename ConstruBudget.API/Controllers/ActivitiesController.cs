using AutoMapper;
using ConstruBudget.API.DTOs.Requests;
using ConstruBudget.API.DTOs.Responses;
using ConstruBudget.Domain.Entities;
using ConstruBudget.Domain.Exceptions;
using ConstruBudget.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ConstruBudget.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActivitiesController : ControllerBase
{
    private readonly IActivityRepository _activityRepository;
    private readonly IGenericRepository<Activity> _repository;
    private readonly IMapper _mapper;

    public ActivitiesController(
        IActivityRepository activityRepository,
        IGenericRepository<Activity> repository,
        IMapper mapper)
    {
        _activityRepository = activityRepository;
        _repository = repository;
        _mapper = mapper;
    }

    /// <summary>Lista todas las actividades con su capítulo (para el dropdown agrupado).</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ActivityResponse>>> GetAll()
    {
        var activities = await _activityRepository.GetAllWithChapterAsync();
        return Ok(_mapper.Map<IEnumerable<ActivityResponse>>(activities));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ActivityResponse>> GetById(int id)
    {
        var activity = await _activityRepository.GetWithChapterAsync(id)
            ?? throw new NotFoundException("Actividad", id);
        return Ok(_mapper.Map<ActivityResponse>(activity));
    }

    [HttpPost]
    public async Task<ActionResult<ActivityResponse>> Create(CreateActivityRequest request)
    {
        var activity = _mapper.Map<Activity>(request);
        await _repository.AddAsync(activity);
        await _repository.SaveChangesAsync();

        var created = await _activityRepository.GetWithChapterAsync(activity.Id);
        return CreatedAtAction(nameof(GetById), new { id = activity.Id },
            _mapper.Map<ActivityResponse>(created));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ActivityResponse>> Update(int id, UpdateActivityRequest request)
    {
        var activity = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Actividad", id);

        _mapper.Map(request, activity);
        _repository.Update(activity);
        await _repository.SaveChangesAsync();

        var updated = await _activityRepository.GetWithChapterAsync(activity.Id);
        return Ok(_mapper.Map<ActivityResponse>(updated));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var activity = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Actividad", id);

        _repository.Delete(activity);
        await _repository.SaveChangesAsync();
        return NoContent();
    }
}
