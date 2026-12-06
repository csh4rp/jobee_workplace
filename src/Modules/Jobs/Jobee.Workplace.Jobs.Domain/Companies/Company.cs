using Jobee.Workplace.Jobs.Domain.Shared;
using Jobee.Workplace.Shared.Domain;

namespace Jobee.Workplace.Jobs.Domain.Companies;

public class Company : Entity<Guid>
{
    public string Name { get; private set; }
    
    public string Description { get; private set; }
    
    public Address Address { get; private set; }

    private Company(Guid id, string name, string description, Address address)
    {
        Id = id;
        Name = name;
        Description = description;
        Address = address;
    }

    /// <summary>Creates a new company and raises <see cref="CompanyCreated"/>.</summary>
    public static Company CreateNew(Guid id, string name, string description, Address address)
    {
        var company = new Company(id, name, description, address);
        company.EnqueueEvent(new CompanyCreated(id));
        return company;
    }

    public void Update(string name, string description, Address address)
    {
        if (Name == name && Description == description && Address == address)
        {
            return;
        }
        
        Name = name;
        Description = description;
        Address = address;
        EnqueueEvent(new CompanyUpdated(Id));
    }
    
    public static Company Create(Guid id, string name, string description, Address address) => 
        new(id, name, description, address);
}