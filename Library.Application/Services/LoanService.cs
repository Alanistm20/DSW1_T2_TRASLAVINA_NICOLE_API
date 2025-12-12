using AutoMapper;
using Library.Application.DTOs;
using Library.Application.Interfaces;
using Library.Domain.Entities;
using Library.Domain.Ports.Out;

namespace Library.Application.Services;

public class LoanService : ILoanService
{
    private readonly IUnitOfWork _unit;
    private readonly IMapper _mapper;

    public LoanService(IUnitOfWork unit, IMapper mapper)
    {
        _unit = unit;
        _mapper = mapper;
    }

    public async Task<IEnumerable<LoanDto>> GetAllAsync()
    {
        var loans = await _unit.Loans.GetAllAsync();
        return _mapper.Map<IEnumerable<LoanDto>>(loans);
    }

    public async Task CreateAsync(CreateLoanDto dto)
    {
        var loan = _mapper.Map<Loan>(dto);
        await _unit.Loans.AddAsync(loan);
        await _unit.SaveChangesAsync();
        
    }
}
