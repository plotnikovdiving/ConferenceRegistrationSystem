
using Microsoft.AspNetCore.Mvc;
using UserRequestsSystem.Models;
using UserRequestsSystem.Services;
namespace UserRequestsSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RequestsController : ControllerBase
{
    private readonly IRequestService _service;
    public RequestsController(IRequestService service){_service=service;}

    [HttpGet]
    public IActionResult GetAll()=>Ok(_service.GetAll());

    [HttpGet("{id}")]
    public IActionResult Get(Guid id)
    {
        var item=_service.GetById(id);
        return item==null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public IActionResult Create(UserRequest request)
    {
        _service.Create(request);
        return Ok(request);
    }

    [HttpPut("{id}")]
    public IActionResult Update(Guid id, UserRequest request)
    {
        request.Id=id;
        _service.Update(request);
        return Ok(request);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        _service.Delete(id);
        return Ok();
    }
}
