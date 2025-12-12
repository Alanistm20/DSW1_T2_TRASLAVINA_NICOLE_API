using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Library.Domain.Entities;
using Library.Domain.Ports.Out;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class LoanRepository : Repository<Loan>, ILoanRepository
{
    public LoanRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<Loan>> GetActiveLoansAsync()
        => await _context.Loans
            .Include(l => l.Book)
            .Where(l => l.Status == "Active")
            .AsNoTracking()
            .ToListAsync();
}
