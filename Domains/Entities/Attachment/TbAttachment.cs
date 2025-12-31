using Common.Enumerations.Attachment;
using Common.Enumerations.CommonEntities;
using Domains.Entities.Base;
using Domains.Entities.Purchase.PurchaseInvoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Attachment
{
    public class TbAttachment : BaseEntity
    {
        public Guid ReferenceId { get; set; }
        public AttachmentReferenceType ReferenceType { get; set; }
        public string FileName { get; set; } = null!;
        public string FileType { get; set; } = null!;
        public long FileSize { get; set; }
        public string FilePath { get; set; } = null!;
        public string? Description { get; set; }
    }
}
