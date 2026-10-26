using Asp.Versioning;
using Jobee.Workplace.Jobs.RestApi.Categories;
using Jobee.Workplace.Jobs.RestApi.Companies;
using Jobee.Workplace.Jobs.RestApi.Offers;

namespace Jobee.Workplace.Jobs.RestApi;

public static class JobsEndpoints
{
    public static void MapJobsEndpoints(this WebApplication app)
    {
        // The version is read from the media type, e.g. "Accept: application/json; v=1.0".
        // Endpoints serve every version in the set unless narrowed with MapToApiVersion.
        var versionSet = app.NewApiVersionSet("Jobs")
            .HasApiVersion(new ApiVersion(1, 0))
            .Build();

        var jobs = app.MapGroup(string.Empty)
            .WithApiVersionSet(versionSet)
            .WithGroupName("jobs");

        jobs.MapCompanyEndpoints();
        jobs.MapCategoryEndpoints();
        jobs.MapOfferEndpoints();
    }
}
