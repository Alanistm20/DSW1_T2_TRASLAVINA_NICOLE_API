using AutoMapper;
using Library.Application.DTOs;
using Library.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Library.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Book, BookDto>();
        CreateMap<CreateBookDto, Book>();

        CreateMap<Loan, LoanDto>()
            .ForMember(dest => dest.BookTitle,
                       opt => opt.MapFrom(src => src.Book.Title));
    }
}
