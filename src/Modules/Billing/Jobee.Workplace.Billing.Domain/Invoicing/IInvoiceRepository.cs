namespace Jobee.Workplace.Billing.Domain.Invoicing;

public interface IInvoiceRepository
{
    Task<Invoice> GetByIdAsync(Guid invoiceId, CancellationToken cancellationToken);

    Task AddAsync(Invoice invoice, CancellationToken cancellationToken);

    Task UpdateAsync(Invoice invoice, CancellationToken cancellationToken);
}
