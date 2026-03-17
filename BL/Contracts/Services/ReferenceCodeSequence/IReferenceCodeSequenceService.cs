using Common.Enumerations.ReferenceCodeCounter;

namespace BL.Contracts.Services.ReferenceCodeSequence
{
    public interface IReferenceCodeSequenceService
    {
        Task<string> GenerateAsync(ReferenceCodeType type);
    }
}
