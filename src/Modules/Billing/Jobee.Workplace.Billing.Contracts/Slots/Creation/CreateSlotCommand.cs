using Jobee.Workplace.Shared.Contracts.Commands;

namespace Jobee.Workplace.Billing.Contracts.Slots.Creation;

/// <summary>Creates a slot for an order whose invoice has been paid.</summary>
public record CreateSlotCommand(Guid SlotId, Guid InvoiceId, Guid OrderId) : CommandBase;
