using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.Services.ReferenceCodeSequence;
using Common.Enumerations.ReferenceCodeCounter;
using Common.Extensions.ReferenceCodeSequence;
using Common.StaticClasses;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.ReferenceCodeSequence;
using Serilog;

namespace BL.Services.ReferenceCodeSequence
{
    public class ReferenceCodeSequenceService : IReferenceCodeSequenceService
    {
        private readonly ILogger _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITimeZoneService _timeZoneService;
        private readonly IRequestContextService _requestContext;

        public ReferenceCodeSequenceService(
            ILogger logger,
            IUnitOfWork unitOfWork,
            ITimeZoneService timeZoneService,
            IRequestContextService requestContext)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _requestContext = requestContext;
            _timeZoneService = timeZoneService;
        }

        public async Task<string> GenerateAsync(ReferenceCodeType type)
        {
            try
            {
                var prefix = type.GetPrefix();

                // === التعديل الوحيد هنا ===
                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

                // لو التوقيت مش متعدى، دي مشكلة إعدادية أساسية، والعمارة لازم تقف
                if (orgTimeZone == null)
                {
                    throw new InvalidOperationException("Time zone is not configured for this organization.");
                }

                var currentYear = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, orgTimeZone).Year;

                var counter = await _unitOfWork
                    .TableRepository<TbReferenceCodeSequence>()
                    .FindAsync(x => x.Type == type && x.Year == currentYear);

                if (counter == null)
                {
                    counter = new TbReferenceCodeSequence
                    {
                        Type = type,
                        Prefix = prefix,
                        Year = currentYear,
                        LastNumber = 0
                    };
                    await _unitOfWork
                        .TableRepository<TbReferenceCodeSequence>()
                        .CreateAsync(counter);
                }

                counter.LastNumber += 1;

                await _unitOfWork
                    .TableRepository<TbReferenceCodeSequence>()
                    .UpdateAsync(counter);

                return $"{prefix}{ReferenceCodePrefixes.Separator}{currentYear}{ReferenceCodePrefixes.Separator}{counter.LastNumber:D4}";
            }
            catch (Exception ex)
            {
                // الـ catch بتاعك الأصلي هيلقى الاستثناء ده ويسجله ويرميه تاني
                _logger.Error(ex, $"Error generating reference code for type {type}");
                throw;
            }
        }
    }
}
