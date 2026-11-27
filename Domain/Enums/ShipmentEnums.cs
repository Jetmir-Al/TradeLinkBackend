namespace TradeLinkBackend.Domain.Enums;

public enum ShipmentStatus
{
    Preparing = 1,
    InTransit = 2,
    AtRegionalHub = 3,
    OutForDelivery = 4,
    Delivered = 5,
    Exception = 6
}

public enum ReceivingCondition
{
    Pending = 0,
    GoodCondition = 1,
    DamagedOrShort = 2
}
