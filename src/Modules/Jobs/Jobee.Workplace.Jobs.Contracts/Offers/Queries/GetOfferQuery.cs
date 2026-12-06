using Jobee.Workplace.Jobs.Contracts.Offers.Shared;
using Paramore.Darker;

namespace Jobee.Workplace.Jobs.Contracts.Offers.Queries;

public record GetOfferQuery(Guid OfferId) : IQuery<OfferModel>;