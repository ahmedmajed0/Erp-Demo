using BL.Contracts.GeneralService.CMS;
using BL.Contracts.GeneralService.DateTimeSettings;
using DAL.Contracts.Repositories;
using DAL.Exceptions;
using Domains.Entities.Organization;
using Serilog;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.GeneralService.DateTimeSettings
{
    public class TimeZoneService : ITimeZoneService
    {
        private readonly ITableRepository<TbOrganization> _organizationRepository;
        private readonly ICacheService _cacheService;
        private readonly ILogger _logger;

        // ✅ Cache Key Constants
        private const string CacheKeyPrefix = "timezone_org_";
        private static readonly TimeSpan CacheExpiration = TimeSpan.FromHours(24);

        public TimeZoneService(
            ITableRepository<TbOrganization> organizationRepository,
            ICacheService cacheService,
            ILogger logger)
        {
            _organizationRepository = organizationRepository;
            _cacheService = cacheService;
            _logger = logger;
        }

        public async Task<TimeZoneInfo> GetOrganizationTimeZoneAsync(Guid organizationId)
        {
            try
            {
                var cacheKey = $"{CacheKeyPrefix}{organizationId}";

                //  Check Cache
                var cachedTzId = _cacheService.Get<string>(cacheKey);
                if (!string.IsNullOrEmpty(cachedTzId))
                    return TimeZoneInfo.FindSystemTimeZoneById(cachedTzId);

                //  جيب من الـ DB
                var organization = await _organizationRepository.FindWithIncludeAsync(
                    o => o.Id == organizationId,
                    o => o.Country
                );

                if (organization == null)
                    throw new NotFoundException($"Organization with ID {organizationId} not found.", _logger);

                if (organization.Country == null)
                    throw new InvalidOperationException($"Organization {organizationId} does not have a country assigned.");

                //  Cache الـ TimeZoneId (String أخف من TimeZoneInfo Object)
                _cacheService.Set(cacheKey, organization.Country.TimeZoneId, CacheExpiration);

                return TimeZoneInfo.FindSystemTimeZoneById(organization.Country.TimeZoneId);
            }
            catch (TimeZoneNotFoundException ex)
            {
                _logger.Error(ex, $"Invalid TimeZoneId for organization {organizationId}");
                throw new InvalidOperationException("Invalid TimeZone configuration for organization", ex);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error getting timezone for organization {organizationId}");
                throw;
            }
        }

        public async Task<string> GetOrganizationTimeZoneIdAsync(Guid organizationId)
        {
            try
            {
                var cacheKey = $"{CacheKeyPrefix}{organizationId}";

                // ✅ Check Cache
                var cachedTzId = _cacheService.Get<string>(cacheKey);
                if (!string.IsNullOrEmpty(cachedTzId))
                    return cachedTzId;

                var organization = await _organizationRepository.FindWithIncludeAsync(
                    o => o.Id == organizationId,
                    o => o.Country
                );

                if (organization?.Country == null)
                    throw new InvalidOperationException($"Organization {organizationId} does not have a country assigned.");

                _cacheService.Set(cacheKey, organization.Country.TimeZoneId, CacheExpiration);

                return organization.Country.TimeZoneId;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error getting timezone ID for organization {organizationId}");
                throw;
            }
        }

        //  امسح الـ Cache لو الدولة اتغيرت
        public void ClearCache(Guid organizationId)
        {
            var cacheKey = $"{CacheKeyPrefix}{organizationId}";
            _cacheService.Remove(cacheKey);
            _logger.Information($"Cleared timezone cache for organization {organizationId}");
        }
    }
}
