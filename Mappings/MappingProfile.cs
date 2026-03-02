using AutoMapper;
using Project.Entities;
using Project.DTOs;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Project.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<CreateCustomerDto, Customer>();
        CreateMap<Customer, CustomerResponseDto>();

        CreateMap<InvoiceRowDto, InvoiceRow>().ReverseMap();
        CreateMap<CreateInvoiceDto, Invoice>();
        CreateMap<Invoice, InvoiceResponseDto>();
    }
}