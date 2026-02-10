namespace BL.Contracts.GeneralService.DateTimeSettings
{
    public interface IDateTimeService
    {
        Task<TimeZoneInfo> GetTimeZoneInfoAsync();
        Task<DateTime> ConvertToLocalAsync(DateTime utcDate);
        Task<DateTime> ConvertToUtcAsync(DateTime localDate);
        Task<DateTime> GetCurrentLocalTimeAsync();
    }
}
