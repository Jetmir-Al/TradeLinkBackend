namespace TradeLinkBackend.Domain.Enums;

public enum RfqStatus
{
    Draft = 1,
    OpenAwaitingQuote = 2,
    QuoteReceived = 3,
    CounterOffered = 4,
    ConvertedToPo = 5,
    Rejected = 6,
    Expired = 7
}
