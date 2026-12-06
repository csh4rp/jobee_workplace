using Jobee.Workplace.Shared.Contracts.Commands;

namespace Jobee.Workplace.Jobs.Contracts.Offers.Publication;

public record UnpublishOfferCommand : CommandBase
{
    public Guid OfferId { get; private set; }
    
    public void SetOfferId(Guid offerId) =>  OfferId = offerId;

}