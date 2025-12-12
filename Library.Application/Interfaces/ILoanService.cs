using Library.Application.DTOs;

namespace Library.Application.Interfaces;

public interface ILoanService
{
    Task<IEnumerable<LoanDto>> GetAllAsync();
    Task CreateAsync(CreateLoanDto dto);
}
