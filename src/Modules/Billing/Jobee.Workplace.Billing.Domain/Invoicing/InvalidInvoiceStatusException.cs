namespace Jobee.Workplace.Billing.Domain.Invoicing;

public class InvalidInvoiceStatusException : Exception
{
    public InvalidInvoiceStatusException(string message) : base(message)
    {
    }
}