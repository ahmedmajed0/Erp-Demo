using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Resources;
using Resources.Enumerations;
using Shared.DTOs.Purchase.SupplierPayments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Documents.Purchase.SupplierPayment
{
    public class SupplierPaymentPdfDocument : IDocument
    {
        private readonly IEnumerable<VwSupplierPaymentDetailDto> _items;
        private readonly bool _isArabic;

        private static readonly string TextPrimary = "#1F2937";
        private static readonly string TextSecondary = "#4B5563";
        private static readonly string BgLight = "#F1F3F5";
        private static readonly string BorderColor = "#D1D5DB";
        private static readonly string Primary = "#000000";

        public SupplierPaymentPdfDocument(IEnumerable<VwSupplierPaymentDetailDto> items)
        {
            _items = items;
            _isArabic = ResourceManager.CurrentLanguage == Language.Arabic;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            var first = _items.First();
            var itemsList = _items.ToList();

            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(35);

                if (_isArabic) page.ContentFromRightToLeft();
                else page.ContentFromLeftToRight();

                page.DefaultTextStyle(s =>
                    s.FontFamily("Segoe UI").FontSize(10).FontColor(TextPrimary));

                page.Header().Element(c => ComposeHeader(c, first));
                page.Content().PaddingTop(14).Column(col =>
                {
                    col.Spacing(10);
                    col.Item().Element(c => ComposeInfoSection(c, first, itemsList));
                    col.Item().Element(c => ComposeItemsTable(c, itemsList));
                });
                page.Footer().Element(ComposeFooter);
            });
        }

        private void ComposeHeader(IContainer c, VwSupplierPaymentDetailDto first)
        {
            c.BorderBottom(1).BorderColor(BorderColor).PaddingBottom(12).Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    col.Spacing(4);
                    col.Item()
                       .Text(ErpResources.TransactionDetails + " " + first.ReferenceCode)
                       .Bold().FontSize(15).FontColor(Primary);

                    col.Item()
                       .Text($"{ErpResources.TransactionDate}: {first.PaymentDateFormatted}")
                       .FontColor(TextSecondary);
                });
            });
        }

        private void ComposeInfoSection(IContainer c, VwSupplierPaymentDetailDto first, List<VwSupplierPaymentDetailDto> items)
        {
            c.Border(1).BorderColor(BorderColor).Background("#FFFFFF").Padding(10).Column(col =>
            {
                col.Spacing(6);
                col.Item().Text(ErpResources.TransactionDetails).Bold().FontSize(11);
                col.Item().LineHorizontal(1).LineColor(BorderColor);

                col.Item().PaddingTop(5).Row(row =>
                {
                    row.RelativeItem().Column(left =>
                    {
                        ComposeField(left, ErpResources.Supplier, first.SupplierName);
                        ComposeField(left, ErpResources.TransactionAccountDropdown, first.AccountName);
                        ComposeField(left, ErpResources.PayOldInvoicesFirst, first.PayOldFirst ? GeneralResources.Yes : GeneralResources.No);
                        ComposeField(left, FormResources.Description, first.Description);
                    });

                    row.RelativeItem().Column(right =>
                    {
                        ComposeField(right, ErpResources.ReferenceCode, first.ReferenceCode);
                        ComposeField(right, ErpResources.Invoices, items.Count.ToString());
                        ComposeField(right, ErpResources.TotalAmount, items.Sum(x => x.PaidAmount).ToString("N2"));
                    });
                });
            });
        }

        private void ComposeField(ColumnDescriptor col, string label, string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            col.Item().Row(r =>
            {
                r.RelativeItem().Text(label + ":").FontColor(TextSecondary);
                r.RelativeItem().Text(value);
            });
        }

        private void ComposeItemsTable(IContainer c, List<VwSupplierPaymentDetailDto> items)
        {
            c.Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    cols.ConstantColumn(40);
                    cols.RelativeColumn(2f);
                    cols.RelativeColumn(2f);
                    cols.RelativeColumn(2f);
                });

                table.Header(h =>
                {
                    void HCell(string text)
                    {
                        h.Cell().Background(BgLight).Padding(8)
                         .AlignCenter().Text(text).Bold().FontSize(10).FontColor(TextPrimary);
                    }

                    HCell("#");
                    HCell(ErpResources.ReferenceCode);
                    HCell(ErpResources.DueDate);
                    HCell(ErpResources.TotalAmount);
                });

                for (var i = 0; i < items.Count; i++)
                {
                    var item = items[i];
                    table.Cell().PaddingVertical(6).PaddingHorizontal(8).AlignCenter().Text((i + 1).ToString());
                    table.Cell().PaddingVertical(6).PaddingHorizontal(8).AlignCenter().Text(item.InvoiceReferenceCode);
                    table.Cell().PaddingVertical(6).PaddingHorizontal(8).AlignCenter().Text(item.DueDateFormatted);
                    table.Cell().PaddingVertical(6).PaddingHorizontal(8).AlignCenter().Text(item.PaidAmount.ToString("N2")).Bold();
                }
            });
        }

        private void ComposeFooter(IContainer c)
        {
            c.Column(col =>
            {
                col.Item().LineHorizontal(1);
                col.Item().AlignCenter().Text(ErpResources.ThankYouMessage).FontColor(TextSecondary);
            });
        }
    }
}
