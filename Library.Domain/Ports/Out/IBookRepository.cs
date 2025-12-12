using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Library.Domain.Entities;

namespace Library.Domain.Ports.Out;

public interface IBookRepository : IRepository<Book>
{
    Task<Book?> GetByISBNAsync(string isbn);
}
