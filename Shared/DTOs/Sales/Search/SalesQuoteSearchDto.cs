using Common.Enumerations;

namespace Shared.DTOs.Sales.Search
{
    public class SalesQuoteSearchDto : SalesSearchDto
    {
        public ExtendedDocumentStatus? Status { get; set; }
    }
}
