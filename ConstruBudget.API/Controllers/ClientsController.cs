using AutoMapper;
using ConstruBudget.API.DTOs.Requests;
using ConstruBudget.API.DTOs.Responses;
using ConstruBudget.Domain.Entities;
using ConstruBudget.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ConstruBudget.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly IClientService _clientService;
    private readonly IMapper _mapper;

    public ClientsController(IClientService clientService, IMapper mapper)
    {
        _clientService = clientService;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientResponse>>> GetAll()
    {
        var clients = await _clientService.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<ClientResponse>>(clients));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClientResponse>> GetById(int id)
    {
        var client = await _clientService.GetByIdAsync(id);
        return Ok(_mapper.Map<ClientResponse>(client));
    }

    [HttpPost]
    public async Task<ActionResult<ClientResponse>> Create(CreateClientRequest request)
    {
        var client = await _clientService.CreateAsync(_mapper.Map<Client>(request));
        var response = _mapper.Map<ClientResponse>(client);
        return CreatedAtAction(nameof(GetById), new { id = client.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ClientResponse>> Update(int id, UpdateClientRequest request)
    {
        var client = await _clientService.UpdateAsync(id, _mapper.Map<Client>(request));
        return Ok(_mapper.Map<ClientResponse>(client));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _clientService.DeleteAsync(id);
        return NoContent();
    }
}
