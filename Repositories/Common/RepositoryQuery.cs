namespace TradeLinkBackend.Repositories.Common;

internal static class RepositoryQuery
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;

    public static int NormalizePage(int page) => page < 1 ? 1 : page;

    public static int NormalizePageSize(int pageSize) =>
        pageSize < 1 ? DefaultPageSize : Math.Min(pageSize, MaxPageSize);

    public static int Skip(int page, int pageSize) => (page - 1) * pageSize;

    public static string ToContainsPattern(string searchTerm) =>
        $"%{Escape(searchTerm.Trim())}%";

    public static string Escape(string value) =>
        value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}
