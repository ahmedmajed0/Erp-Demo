using Common.Enumerations.Attachment;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Attachment
{
    public class AttachmentDto : BaseDto
    {
        public Guid ReferenceId { get; set; }
        [ValidateNever]
        public AttachmentReferenceType ReferenceType { get; set; }
        public string FileName { get; set; } = null!;
        public string FileType { get; set; } = null!;
        public long FileSize { get; set; }
        public string FilePath { get; set; } = null!;
        public string? Description { get; set; }
    }
}
