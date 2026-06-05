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
public class ClientsController : ControllerBase
{
    private readonly IGenericRepository<Client> _repository;
    private readonly IMapper _mapper;

    public ClientsController(IGenericRepository<Client> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientResponse>>> GetAll()
    {
        var clients = await _repository.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<ClientResponse>>(
            clients.OrderBy(c => c.Name)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClientResponse>> GetById(int id)
    {
        var client = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Cliente", id);
        return Ok(_mapper.Map<ClientResponse>(client));
    }

    [HttpPost]
    public async Task<ActionResult<ClientResponse>> Create(CreateClientRequest request)
    {
        var client = _mapper.Map<Client>(request);
        await _repository.AddAsync(client);
        await _repository.SaveChangesAsync();

        var response = _mapper.Map<ClientResponse>(client);
        return CreatedAtAction(nameof(GetById), new { id = client.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ClientResponse>> Update(int id, UpdateClientRequest request)
    {
        var client = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Cliente", id);

        _mapper.Map(request, client);
        _repository.Update(client);
        await _repository.SaveChangesAsync();

        return Ok(_mapper.Map<ClientResponse>(client));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var client = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Cliente", id);

        _repository.Delete(client);
        await _repository.SaveChangesAsync();
        return NoContent();
    }
}
