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
public class MaterialsController : ControllerBase
{
    private readonly IGenericRepository<Material> _repository;
    private readonly IMapper _mapper;

    public MaterialsController(IGenericRepository<Material> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MaterialResponse>>> GetAll()
    {
        var materials = await _repository.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<MaterialResponse>>(
            materials.OrderBy(m => m.Name)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MaterialResponse>> GetById(int id)
    {
        var material = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Material", id);
        return Ok(_mapper.Map<MaterialResponse>(material));
    }

    [HttpPost]
    public async Task<ActionResult<MaterialResponse>> Create(CreateMaterialRequest request)
    {
        var material = _mapper.Map<Material>(request);
        await _repository.AddAsync(material);
        await _repository.SaveChangesAsync();

        var response = _mapper.Map<MaterialResponse>(material);
        return CreatedAtAction(nameof(GetById), new { id = material.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MaterialResponse>> Update(int id, UpdateMaterialRequest request)
    {
        var material = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Material", id);

        _mapper.Map(request, material);
        _repository.Update(material);
        await _repository.SaveChangesAsync();

        return Ok(_mapper.Map<MaterialResponse>(material));
    }

    /// <summary>Actualiza solo el precio de un material (caso de uso frecuente).</summary>
    [HttpPut("{id:int}/price")]
    public async Task<ActionResult<MaterialResponse>> UpdatePrice(int id, UpdatePriceRequest request)
    {
        var material = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Material", id);

        material.UnitPrice = request.UnitPrice;
        _repository.Update(material);
        await _repository.SaveChangesAsync();

        return Ok(_mapper.Map<MaterialResponse>(material));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var material = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Material", id);

        _repository.Delete(material);
        await _repository.SaveChangesAsync();
        return NoContent();
    }
}
