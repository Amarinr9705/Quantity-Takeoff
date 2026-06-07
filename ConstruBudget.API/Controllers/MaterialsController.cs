using AutoMapper;
using ConstruBudget.API.DTOs.Requests;
using ConstruBudget.API.DTOs.Responses;
using ConstruBudget.Domain.Entities;
using ConstruBudget.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ConstruBudget.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MaterialsController : ControllerBase
{
    private readonly IMaterialService _materialService;
    private readonly IMapper _mapper;

    public MaterialsController(IMaterialService materialService, IMapper mapper)
    {
        _materialService = materialService;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MaterialResponse>>> GetAll()
    {
        var materials = await _materialService.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<MaterialResponse>>(materials));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MaterialResponse>> GetById(int id)
    {
        var material = await _materialService.GetByIdAsync(id);
        return Ok(_mapper.Map<MaterialResponse>(material));
    }

    [HttpPost]
    public async Task<ActionResult<MaterialResponse>> Create(CreateMaterialRequest request)
    {
        var material = await _materialService.CreateAsync(_mapper.Map<Material>(request));
        var response = _mapper.Map<MaterialResponse>(material);
        return CreatedAtAction(nameof(GetById), new { id = material.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MaterialResponse>> Update(int id, UpdateMaterialRequest request)
    {
        var material = await _materialService.UpdateAsync(id, _mapper.Map<Material>(request));
        return Ok(_mapper.Map<MaterialResponse>(material));
    }

    /// <summary>Actualiza solo el precio de un material (caso de uso frecuente).</summary>
    [HttpPut("{id:int}/price")]
    public async Task<ActionResult<MaterialResponse>> UpdatePrice(int id, UpdatePriceRequest request)
    {
        var material = await _materialService.UpdatePriceAsync(id, request.UnitPrice);
        return Ok(_mapper.Map<MaterialResponse>(material));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _materialService.DeleteAsync(id);
        return NoContent();
    }
}
