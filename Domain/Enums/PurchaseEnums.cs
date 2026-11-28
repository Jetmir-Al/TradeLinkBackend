namespace TradeLinkBackend.Domain.Enums;

public enum PurchaseOrderStatus
{
    Draft = 1,
    PendingApproval = 2,
    Processing = 3,
    InTransit = 4,
    Delivered = 5,
    Cancelled = 6,
    Disputed = 7
}

public enum ApprovalAction
{
    Submitted = 1,
    Approved = 2,
    Rejected = 3
}


public enum OrderDirection
{
    All = 0,
    Buying = 1,
    Selling = 2
}