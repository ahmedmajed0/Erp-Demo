using BL.Contracts.Services.Base;
using Domains.Entities.Attachment;
using Shared.DTOs.Attachment;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Attachment
{
    public interface IAttachmentService : IBaseService<TbAttachment, AttachmentDto>
    {
        Task<OperationResult> UploadAttachmentsAsync(UploadAttachmentsDto uploadAttachmentsDto);
        Task<List<AttachmentDto>> GetAttachmentsByReferenceIdAsync(Guid referenceId);
    }
}
