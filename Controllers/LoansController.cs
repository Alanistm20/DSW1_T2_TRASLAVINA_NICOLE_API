using Library.Application.Interfaces;
using Library.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace DSW1_T2_TRASLAVINA_NICOLE.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private readonly ILoanService _service;

    public LoansController(ILoanService service)
    {
        _service = service;
    }

    // GET: api/loans
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var loans = await _service.GetAllAsync();
        return Ok(loans);
    }

    // POST: api/loans
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLoanDto dto)
    {
        await _service.CreateAsync(dto);
        return Ok();
    }
}
