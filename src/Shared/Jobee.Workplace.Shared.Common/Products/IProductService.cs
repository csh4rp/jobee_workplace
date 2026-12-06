namespace Jobee.Workplace.Shared.Common.Products;

public interface IProductService
{
    ValueTask<TimeSpan> GetOfferDurationAsync(Guid productId, CancellationToken cancellationToken);
}