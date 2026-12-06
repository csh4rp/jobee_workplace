using Jobee.Workplace.Jobs.Contracts.Offers.Queries;
using Jobee.Workplace.Jobs.Contracts.Offers.Shared;
using Jobee.Workplace.Jobs.Contracts.Shared;
using Jobee.Workplace.Jobs.Domain.Offers;
using Jobee.Workplace.Shared.Application.Pipeline;
using Paramore.Darker;
using Microsoft.EntityFrameworkCore;

namespace Jobee.Workplace.Jobs.Infrastructure.Offers.QueryHandlers;

public class GetOfferQueryHandler : QueryHandlerAsync<GetOfferQuery, OfferModel>
{
    private readonly DbContext _dbContext;

    public GetOfferQueryHandler(DbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [QueryTracing(1)]
    public override async Task<OfferModel> ExecuteAsync(GetOfferQuery request, CancellationToken cancellationToken = default)
    {
        var offer = await _dbContext.Set<Offer>()
            .Where(o => o.Id == request.OfferId)
            .Select(o => new OfferModel
            {
                Id = o.Id,
                CompanyId = o.CompanyId,
                CategoryId = o.CategoryId,
                CreatedAt = o.CreatedAt,
                PublishedAt = o.PublishedAt,
                Title = o.Title,
                Description = o.Description,
                WorkType = (WorkTypeModel)o.WorkType,
                ContractType = (ContractTypeModel)o.ContractType,
                Requirements = o.Requirements.Select(r => new OfferRequirementModel
                {
                    Name = r.Name,
                    Level = (KnowledgeLevelModel)r.Level
                }).ToList(),
                Locations = o.Locations.Select(l => new OfferLocationModel
                {
                    Name = l.Name,
                    Address = l.Address != null ? new AddressModel
                    {
                        City = l.Address.City,
                        Street = l.Address.Street,
                        PostalCode = l.Address.PostalCode,
                        Country = l.Address.Country,
                        FirstLine = l.Address.FirstLine,
                        SecondLine = l.Address.SecondLine
                    } : null
                }).ToList()
            })
            .FirstAsync(cancellationToken);

        return offer;
    }
}


