using BL.Contracts.Services.ReferenceCodeSequence;
using Common.Enumerations.ReferenceCodeCounter;
using Common.Extensions.ReferenceCodeSequence;
using Common.StaticClasses;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.ReferenceCodeSequence;
using Serilog;

namespace BL.Services.ReferenceCodeSequence
{
    public class ReferenceCodeSequenceService : IReferenceCodeSequenceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger _logger;

        public ReferenceCodeSequenceService(IUnitOfWork unitOfWork, ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<string> GenerateAsync(ReferenceCodeType type)
        {
            try
            {
                var prefix = type.GetPrefix(); // ← من الـ Extension

                var counter = await _unitOfWork
                    .TableRepository<TbReferenceCodeSequence>()
                    .FindAsync(x => x.Type == type);

                if (counter == null)
                {
                    counter = new TbReferenceCodeSequence
                    {
                        Type = type,
                        Prefix = prefix,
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

                return $"{prefix}{ReferenceCodePrefixes.Separator}{counter.LastNumber:D4}";
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error generating reference code for type {type}");
                throw;
            }
        }
    }
}
