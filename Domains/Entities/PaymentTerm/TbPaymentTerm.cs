using Domains.Entities.Base;

namespace Domains.Entities.PaymentTerm
{
    public class TbPaymentTerm : BaseEntity 
    {
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public int DueAfterDays { get; set; }
        public string? Description { get; set; }
    }
}
