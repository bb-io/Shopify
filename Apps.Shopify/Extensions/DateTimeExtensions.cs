namespace Apps.Shopify.Extensions;

public static class DateTimeExtensions
{
    public static bool IsInRange(this DateTime? date, DateTime? after, DateTime? before)
    {
        if (after is null && before is null)
            return true;

        return date != null && (after is null || date > after) && (before is null || date < before);
    }
}