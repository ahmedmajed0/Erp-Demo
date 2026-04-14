using Common.Enumerations.ReferenceCodeCounter;
using Domains.Entities.Base;

namespace Domains.Entities.ReferenceCodeSequence
{
    public class TbReferenceCodeSequence : BaseEntity 
    {
        public ReferenceCodeType Type { get; set; } 
        public string Prefix { get; set; } = null!;
        public int Year { get; set; }
        public int LastNumber { get; set; }
    }
}
