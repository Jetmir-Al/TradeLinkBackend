using TradeLinkBackend.Domain.Enums;
using TradeLinkBackend.Domain.Models.RFQ;
using TradeLinkBackend.Domain.Models.Shipments;

namespace TradeLinkBackend.Domain.Models.Organization;

public class Tenant
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string? LogoUrl { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public string? PostalCode { get; set; }
    public string TaxVatId { get; set; }
    public AccountType AccountType { get; set; }
    public bool IsActive { get; set; }
    public decimal? CreditLimit { get; set; }
    public decimal? AvailableCredit { get; set; }
    public string DefaultCurrency { get; set; } = "USD";
    public bool IsVerified { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Role> Roles { get; set; } = new List<Role>();
    public ICollection<Warehouse> Warehouses { get; set; } = new List<Warehouse>();
    public ICollection<Shipment> IncomingShipments { get; set; } = new List<Shipment>();
    public ICollection<Shipment> OutgoingShipments { get; set; } = new List<Shipment>();

    public ICollection<RfqRequest> SentRfqRequests { get; set; } = new List<RfqRequest>();
    public ICollection<RfqRequest> ReceivedRfqRequests { get; set; } = new List<RfqRequest>(); // Where Tenant is Supplier

    public Tenant() { }

    private Tenant(string name, string description, string? logoUrl, string? websiteUrl, string? contactEmail, string? contactPhone, string? address, string? city, string? country, string? postalCode, string taxVatId, AccountType accountType, bool isActive, decimal? creditLimit, decimal? availableCredit, string defaultCurrency)
    {
        Name = name;
        Description = description;
        LogoUrl = logoUrl;
        WebsiteUrl = websiteUrl;
        ContactEmail = contactEmail;
        ContactPhone = contactPhone;
        Address = address;
        City = city;
        Country = country;
        PostalCode = postalCode;
        TaxVatId = taxVatId;
        AccountType = accountType;
        IsActive = isActive;
        CreditLimit = creditLimit;
        AvailableCredit = availableCredit;
        DefaultCurrency = defaultCurrency;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    private Tenant(string name, string description, string? logoUrl, string? websiteUrl, string? contactEmail, string? contactPhone, string? address, string? city, string? country, string? postalCode, string defaultCurrency)
    {
        Name = name;
        Description = description;
        LogoUrl = logoUrl;
        WebsiteUrl = websiteUrl;
        ContactEmail = contactEmail;
        ContactPhone = contactPhone;
        Address = address;
        City = city;
        Country = country;
        PostalCode = postalCode;
        DefaultCurrency = defaultCurrency;
    }

    public static Tenant Create(string name, string description, string? logoUrl, string? websiteUrl, string? contactEmail, string? contactPhone, string? address, string? city, string? country, string? postalCode, string taxVatId, AccountType accountType, bool isActive, decimal? creditLimit, decimal? availableCredit, string defaultCurrency)
        => new Tenant(name, description, logoUrl, websiteUrl, contactEmail, contactPhone, address, city, country, postalCode, taxVatId, accountType, isActive, creditLimit, availableCredit, defaultCurrency);

    public static Tenant Update(string name, string description, string? logoUrl, string? websiteUrl, string? contactEmail, string? contactPhone, string? address, string? city, string? country, string? postalCode, string defaultCurrency)
    => new Tenant(name, description, logoUrl, websiteUrl, contactEmail, contactPhone, address, city, country, postalCode, defaultCurrency);
}


