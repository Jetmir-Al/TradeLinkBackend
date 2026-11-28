namespace TradeLinkBackend.Domain.Enums;

public enum PartnershipStatus
{
    Pending = 1,
    Verified = 2,
    Suspended = 3
}

public enum PaymentTerms
{
    Prepaid = 0,
    Net15 = 15,
    Net30 = 30,
    Net45 = 45,
    Net60 = 60
}

public enum PartnerRoleFilter {
    All = 0, 
    Suppliers = 1, 
    Buyers = 2 
}
