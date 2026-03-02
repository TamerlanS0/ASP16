using Project.Data;
using Microsoft.EntityFrameworkCore;

namespace Project.Services;

public class TaskStatusChangeRequirement
{
    private readonly AppDbContext _context;

    public TaskStatusChangeRequirement(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> CanChangeStatus(Guid userId, string userRole, Guid invoiceId)
    {
        if (userRole == "Admin") return true;

        var invoice = await _context.Invoices.FindAsync(invoiceId);
        if (invoice == null) return false;

        return false;
    }
}