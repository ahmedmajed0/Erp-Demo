using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.GeneralModels.ResultModels
{
    namespace Shared.GeneralModels.ResultModels
    {
        public class PdfResult
        {
            public byte[] PdfBytes { get; set; } = [];
            public string FileName { get; set; } = string.Empty;
            public string ContentType { get; set; } = "application/pdf";

            public static PdfResult Success(byte[] pdfBytes, string referenceCode, string prefix = "Document")
            {
                return new PdfResult
                {
                    PdfBytes = pdfBytes,
                    FileName = $"{prefix}_{referenceCode}.pdf",
                    ContentType = "application/pdf"
                };
            }
        }
    }
}
