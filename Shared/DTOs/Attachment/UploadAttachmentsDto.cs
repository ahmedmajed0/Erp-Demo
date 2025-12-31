using Common.Enumerations.Attachment;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Attachment
{
    public class UploadAttachmentsDto
    {
        public Guid ReferenceId { get; set; }
        public AttachmentReferenceType ReferenceType { get; set; }
        public List<AttachmentDto> ExistingAttachments { get; set; } = new();
        public List<IFormFile> NewAttachments { get; set; } = new();
        public string UploadPath { get; set; } = null!;
    }
}
