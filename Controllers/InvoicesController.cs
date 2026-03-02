using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.DTOs;
using Project.Entities;
using Project.Services;

namespace Project.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly TaskStatusChangeRequirement _requirement;

    public InvoicesController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
        _requirement = new TaskStatusChangeRequirement(context);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] QueryParameters queryParameters)
    {
        var query = _context.Invoices.Include(i => i.Rows).AsQueryable();

        var invoices = await query
            .Skip((queryParameters.PageNumber - 1) * queryParameters.PageSize)
            .Take(queryParameters.PageSize)
            .ToListAsync();

        return Ok(_mapper.Map<List<InvoiceResponseDto>>(invoices));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Rows)
            .FirstOrDefaultAsync(i => i.Id == id);

        return invoice == null ? NotFound() : Ok(_mapper.Map<InvoiceResponseDto>(invoice));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateInvoiceDto dto)
    {
        var invoice = _mapper.Map<Invoice>(dto);

        invoice.Rows.ForEach(r => r.Sum = r.Quantity * r.Amount);
        invoice.TotalSum = invoice.Rows.Sum(r => r.Sum);

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();

        return Ok(_mapper.Map<InvoiceResponseDto>(invoice));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Edit(Guid id, CreateInvoiceDto dto)
    {
        var invoice = await _context.Invoices.Include(i => i.Rows).FirstOrDefaultAsync(x => x.Id == id);
        if (invoice == null) return NotFound();

        if (invoice.Status != InvoiceStatus.Created)
            return BadRequest("Yalnız 'Created' statusunda olan invoice-lar redaktə oluna bilər.");

        _context.InvoiceRows.RemoveRange(invoice.Rows);
        _mapper.Map(dto, invoice);

        invoice.Rows.ForEach(r => r.Sum = r.Quantity * r.Amount);
        invoice.TotalSum = invoice.Rows.Sum(r => r.Sum);
        invoice.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(_mapper.Map<InvoiceResponseDto>(invoice));
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] InvoiceStatus newStatus)
    {
        var userRole = "Admin";
        var canChange = await _requirement.CanChangeStatus(Guid.Empty, userRole, id);
        if (!canChange)
        {
            return Forbid();
        }

        var invoice = await _context.Invoices.FindAsync(id);
        if (invoice == null) return NotFound();

        invoice.Status = newStatus;
        invoice.UpdatedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}/hard")]
    public async Task<IActionResult> HardDelete(Guid id)
    {
        var invoice = await _context.Invoices.FindAsync(id);
        if (invoice == null) return NotFound();

        if (invoice.Status != InvoiceStatus.Created)
            return BadRequest("Göndərilmiş invoice silinə bilməz.");

        _context.Invoices.Remove(invoice);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}/archive")]
    public async Task<IActionResult> Archive(Guid id)
    {
        var invoice = await _context.Invoices.FindAsync(id);
        if (invoice == null) return NotFound();

        invoice.DeletedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();

        return NoContent();
    }
}