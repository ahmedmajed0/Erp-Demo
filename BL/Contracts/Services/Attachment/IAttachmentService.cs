using BL.Contracts.Services.Base;
using Common.Enumerations.Attachment;
using Domains.Entities.Attachment;
using Domains.Entities.Category;
using Microsoft.AspNetCore.Http;
using Shared.DTOs.Attachment;
using Shared.DTOs.Category;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Attachment
{
    public interface IAttachmentService : IBaseService<TbAttachment, AttachmentDto>
    {
        Task<OperationResult> UploadAttachmentsAsync(UploadAttachmentsDto uploadAttachmentsDto);
        Task<List<AttachmentDto>> GetAttachmentsByReferenceIdAsync(Guid referenceId);
    }
}
