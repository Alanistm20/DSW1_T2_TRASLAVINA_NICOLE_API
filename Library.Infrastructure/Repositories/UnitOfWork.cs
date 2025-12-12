using Library.Domain.Ports.Out;
using Library.Infrastructure.Persistence;

namespace Library.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public IBookRepository Books { get; }
    public ILoanRepository Loans { get; }

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Books = new BookRepository(_context);
        Loans = new LoanRepository(_context);
    }

    public Task<int> SaveChangesAsync()
        => _context.SaveChangesAsync();

    // Alias para que no falle si tu Service usa SaveAsync()
    public Task<int> SaveAsync()
        => _context.SaveChangesAsync();
}
