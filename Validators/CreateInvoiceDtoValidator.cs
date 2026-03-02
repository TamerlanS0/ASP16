using FluentValidation;
using Project.DTOs;

namespace Project.Validators;

public class CreateInvoiceDtoValidator : AbstractValidator<CreateInvoiceDto>
{
    public CreateInvoiceDtoValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty().WithMessage("Musteri secilmelidir");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Baslanngic tarixi bos ola bilmez");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("Son tarix bos ola bilmez")
            .GreaterThan(x => x.StartDate).WithMessage("Son tarix baslangic tarixinden sonra olmalidir");

        RuleFor(x => x.Rows)
            .NotEmpty().WithMessage("error")
            .Must(rows => rows != null && rows.Count > 0).WithMessage("Setirler bos ola bilmez");
    }
}