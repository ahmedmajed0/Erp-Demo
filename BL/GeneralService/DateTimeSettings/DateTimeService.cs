using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.Services.Settings;
using BL.Services.Settings;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.GeneralService.DateTimeSettings
{
    public class DateTimeService : IDateTimeService
    {
        private TimeZoneInfo? _timeZoneInfo;
        private readonly ISettingService _settingService;


        public DateTimeService(ISettingService settingService)
        {
            _settingService = settingService;
        }

        public async Task<TimeZoneInfo> GetTimeZoneInfoAsync()
        {
            if (_timeZoneInfo == null)
            {
                var settings = await _settingService.GetSystemSettings();
                var timeZoneId = settings?.DefaultTimeZoneId ?? "UTC";

                _timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
            }

            return _timeZoneInfo;
        }

        /// <summary>
        /// Converts a UTC date to the configured local time zone.
        /// </summary>
        public async Task<DateTime> ConvertToLocalAsync(DateTime utcDate)
        {
            if (utcDate.Kind == DateTimeKind.Unspecified)
                utcDate = DateTime.SpecifyKind(utcDate, DateTimeKind.Utc);

            var timeZone = await GetTimeZoneInfoAsync();
            return TimeZoneInfo.ConvertTimeFromUtc(utcDate, timeZone);
        }

        /// <summary>
        /// Converts a local time (in the configured time zone) to UTC.
        /// </summary>
        public async Task<DateTime> ConvertToUtcAsync(DateTime localDate)
        {
            var timeZone = await GetTimeZoneInfoAsync();
            return TimeZoneInfo.ConvertTimeToUtc(localDate, timeZone);
        }

        /// <summary>
        /// Gets the current time in the configured local time zone.
        /// </summary>
        public async Task<DateTime> GetCurrentLocalTimeAsync()
        {
            var timeZone = await GetTimeZoneInfoAsync();
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);
        }

    }
}
