using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Library.Application.DTOs;
using Library.Application.Interfaces;
using Library.Domain.Entities;
using Library.Domain.Ports.Out;

namespace Library.Application.Services;

public class BookService : IBookService
{
    private readonly IUnitOfWork _unit;
    private readonly IMapper _mapper;

    public BookService(IUnitOfWork unit, IMapper mapper)
    {
        _unit = unit;
        _mapper = mapper;
    }

    public async Task<IEnumerable<BookDto>> GetAllAsync()
    {
        var books = await _unit.Books.GetAllAsync();
        return _mapper.Map<IEnumerable<BookDto>>(books);
    }

    public async Task<BookDto?> GetByIdAsync(int id)
    {
        var book = await _unit.Books.GetByIdAsync(id);
        return book == null ? null : _mapper.Map<BookDto>(book);
    }

    public async Task<BookDto> CreateAsync(CreateBookDto dto)
    {
        var existing = await _unit.Books.GetByISBNAsync(dto.ISBN);
        if (existing != null)
            throw new InvalidOperationException("El ISBN debe ser único.");

        var entity = _mapper.Map<Book>(dto);
        entity.CreatedAt = DateTime.Now;

        await _unit.Books.AddAsync(entity);
        await _unit.SaveChangesAsync();

        return _mapper.Map<BookDto>(entity);
    }

    public async Task<bool> UpdateAsync(int id, CreateBookDto dto)
    {
        var book = await _unit.Books.GetByIdAsync(id);
        if (book == null) return false;

        // isbn
        if (!string.Equals(book.ISBN, dto.ISBN, StringComparison.OrdinalIgnoreCase))
        {
            var existing = await _unit.Books.GetByISBNAsync(dto.ISBN);
            if (existing != null)
                throw new InvalidOperationException("El ISBN debe ser único.");
        }

        book.Title = dto.Title;
        book.Author = dto.Author;
        book.ISBN = dto.ISBN;
        book.Stock = dto.Stock;

        _unit.Books.Update(book);
        await _unit.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var book = await _unit.Books.GetByIdAsync(id);
        if (book == null) return false;

        _unit.Books.Remove(book);
        await _unit.SaveChangesAsync();

        return true;
    }
}

