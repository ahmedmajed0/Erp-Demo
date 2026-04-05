using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseReturn;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Resources;
using Resources.Enumerations;
using Shared.DTOs.Purchase.PurchaseReturn;

namespace BL.Documents.Purchase.PurchaseReturn
{
    public class PurchaseReturnPdfDocument : IDocument
    {
        private readonly PurchaseReturnPreviewDto _model;
        private readonly bool _isArabic;

        //  Colors
        private static readonly string TextPrimary = "#1F2937";
        private static readonly string TextSecondary = "#4B5563";
        private static readonly string BgLight = "#F1F3F5";
        private static readonly string BorderColor = "#D1D5DB";
        private static readonly string SuccessColor = "#065f46";
        private static readonly string SuccessBg = "#d1fae5";
        private static readonly string WarningColor = "#92400e";
        private static readonly string WarningBg = "#fef3c7";
        private static readonly string DangerColor = "#991b1b";
        private static readonly string DangerBg = "#fee2e2";
        private static readonly string DraftColor = "#4b5563";
        private static readonly string DraftBg = "#e5e7eb";
        private static readonly string Primary = "#000000";


        public PurchaseReturnPdfDocument(PurchaseReturnPreviewDto model)
        {
            _model = model;
            _isArabic = ResourceManager.CurrentLanguage == Language.Arabic;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(35);

                if (_isArabic)
                    page.ContentFromRightToLeft();
                else
                    page.ContentFromLeftToRight();

                page.DefaultTextStyle(s =>
                    s.FontFamily("Segoe UI")
                     .FontSize(10)
                     .FontColor(TextPrimary)
                );

                page.Header().Element(ComposeHeader);

                page.Content().PaddingTop(14).Column(col =>
                {
                    col.Spacing(10);
                    col.Item().Row(row =>
                    {
                        row.Spacing(10);

                        row.RelativeItem().Element(ComposeOrganizationSection);
                        row.RelativeItem().Element(ComposeSupplierSection);
                    });
                    col.Item().Element(ComposeItemsTable);
                    col.Item().Element(ComposeBottomSection);

                });

                page.Footer().Element(ComposeFooter);
            });
        }

        // ================= HEADER =================
        private void ComposeHeader(IContainer c)
        {
            c.BorderBottom(1).BorderColor(BorderColor).PaddingBottom(12).Row(row =>
            {
                // Auto Directiom
                row.RelativeItem().Column(meta =>
                {
                    meta.Spacing(4);

                    meta.Item().Row(r =>
                    {
                        r.AutoItem()
                         .Text(ErpResources.PurchaseReturn + " " + _model.PurchaseReturn.ReferenceCode)
                         .Bold().FontSize(15).FontColor(Primary);

                        r.ConstantItem(10); // Space 

                        r.AutoItem().Element(StatusBadge);
                    });

                    meta.Item()
                        .Text($"{ErpResources.ReturnDate}: {_model.PurchaseReturn.ReturnDate:yyyy-MM-dd}")
                        .FontColor(TextSecondary);
                });

                // 🖼 LOGO  Auto Directiom
                row.AutoItem().Height(60).Element(logo =>
                {
                    var logoPath = _model.PurchaseReturn.OrganizationImagePath;
                    var fullPath = !string.IsNullOrEmpty(logoPath)
                        ? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", "Logo", logoPath)
                        : Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Dashboard", "images.png");

                    if (File.Exists(fullPath))
                        logo.Image(fullPath).FitHeight();
                });
            });
        }

        private void StatusBadge(IContainer c)
        {
            var status = (int)_model.PurchaseReturn.Status;

            string backgroundColor, fontColor;
            switch (status)
            {
                case 1: // Draft
                    backgroundColor = DraftBg;
                    fontColor = DraftColor;
                    break;
                case 2: // Approved
                    backgroundColor = SuccessBg;
                    fontColor = SuccessColor;
                    break;
                case 3: // Cancelled
                    backgroundColor = DangerBg;
                    fontColor = DangerColor;
                    break;
                default: //unknown
                    backgroundColor = DangerBg;
                    fontColor = DangerColor;
                    break;
            }

            c.Background(backgroundColor)
             .Padding(3).PaddingHorizontal(8)
             .Text(_model.PurchaseReturn.StatusText ?? "-")
             .Bold()
             .FontSize(9)
             .FontColor(fontColor);
        }

        // ================= SECTION =================
        private void ComposeSupplierSection(IContainer c)
        {
            ComposeSection(c, ErpResources.SupplierInformation, col =>
            {
                ComposeField(col, FormResources.Name, _model.PurchaseReturn.SupplierName);
                ComposeField(col, ErpResources.Phone, _model.PurchaseReturn.SupplierPhone);
                ComposeField(col, ErpResources.Email, _model.PurchaseReturn.SupplierEmail);
                ComposeField(col, ErpResources.ReferenceCode, _model.PurchaseReturn.SupplierReferenceCode);
            });
        }

        private void ComposeOrganizationSection(IContainer c)
        {
            ComposeSection(c, ErpResources.OrganizationInformation ?? ErpResources.Organization, col =>
            {
                ComposeField(col, FormResources.Name, _model.PurchaseReturn.OrganizationName);
                ComposeField(col, ErpResources.CommercialRegistrationNo, _model.PurchaseReturn.CommercialRegistrationNo);
                ComposeField(col, ErpResources.VATNumber, _model.PurchaseReturn.OrganizationVATNumber);
                ComposeField(col, ErpResources.District, _model.PurchaseReturn.OrganizationDistrict);
            });
        }

        private void ComposeSection(IContainer c, string title, Action<ColumnDescriptor> content)
        {
            c.Border(1)
             .BorderColor(BorderColor)
             .Background("#FFFFFF")
             .Padding(10)
             .Column(col =>
             {
                 col.Spacing(6);

                 col.Item()
                    .Text(title)
                    .Bold()
                    .FontSize(11)
                    .FontColor("#000000");

                 col.Item().LineHorizontal(1).LineColor(BorderColor);

                 col.Item().PaddingTop(5).Column(content);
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

        // ================= TABLE =================
        private void ComposeItemsTable(IContainer c)
        {
            c.Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    cols.RelativeColumn(2.8f);
                    cols.RelativeColumn(1.5f);
                    cols.RelativeColumn(1.5f);
                    cols.RelativeColumn(1.2f);
                    cols.RelativeColumn(1.2f);
                    cols.RelativeColumn(1.7f);
                });

                table.Header(h =>
                {
                    void HCell(string text, bool center = false)
                    {
                        var cell = h.Cell().Background(BgLight).Padding(8);

                        var t = center
                            ? cell.AlignCenter().Text(text)
                            : cell.Text(text);

                        t.Bold().FontSize(10).FontColor(TextPrimary);
                    }

                    HCell(ErpResources.Product);
                    HCell(ErpResources.ReturnedQuantity, true);
                    HCell(ErpResources.UnitPrice, true);
                    HCell(ErpResources.Discount, true);
                    HCell(ErpResources.Tax, true);
                    HCell(ErpResources.Total, true);
                });

                foreach (var item in _model.Items)
                {
                    table.Cell().PaddingVertical(6).PaddingHorizontal(8).Text(item.ProductName);
                    table.Cell().PaddingVertical(6).PaddingHorizontal(8).AlignCenter().Text(item.ReturnedQuantity.ToString());
                    table.Cell().PaddingVertical(6).PaddingHorizontal(8).AlignCenter().Text(item.UnitPrice.ToString("0.00"));
                    table.Cell().PaddingVertical(6).PaddingHorizontal(8).AlignCenter().Text(item.DiscountAmount.ToString("0.00"));
                    table.Cell().PaddingVertical(6).PaddingHorizontal(8).AlignCenter().Text(item.TaxAmount.ToString("0.00"));
                    table.Cell().PaddingVertical(6).PaddingHorizontal(8).AlignCenter().Text(item.TotalPrice.ToString("0.00")).Bold();
                }
            });
        }

        // ================= BOTTOM =================
        private void ComposeBottomSection(IContainer c)
        {
            c.Column(col =>
            {
                col.Item().LineHorizontal(1).LineColor("#D1D5DB");
                col.Item().PaddingTop(5).Row(row =>
                {
                    row.RelativeItem();
                    row.AutoItem().Width(250).Column(bottomCol =>
                    {
                        bottomCol.Item().Element(ComposeSummaryBox);

                        // ======= Usages =======
                        if (_model.Usages != null && _model.Usages.Any())
                        {
                            bottomCol.Item().PaddingTop(10).Element(ComposeUsagesTable);
                        }

                        // ======= Available Balance + Return Status =======
                        bottomCol.Item().PaddingTop(10).Row(statusRow =>
                        {
                            statusRow.RelativeItem()
                                .Text($"{ErpResources.AvailableReturnBalance}: {_model.PurchaseReturn.AvailableBalance:0.00}")
                                .Bold()
                                .FontColor(Primary);

                            statusRow.AutoItem()
                                .Element(c2 => ReturnStatusBadge(c2, _model.PurchaseReturn.ReturnStatus));
                        });
                    });
                });
            });
        }

        private void ReturnStatusBadge(IContainer c, InvoiceReturnStatus status)
        {
            string backgroundColor, fontColor, statusText;

            switch (status)
            {
                case InvoiceReturnStatus.Unused:
                    backgroundColor = DangerBg;
                    fontColor = DangerColor;
                    statusText = ErpResources.UnUsed;
                    break;
                case InvoiceReturnStatus.PartiallyUsed:
                    backgroundColor = WarningBg;
                    fontColor = WarningColor;
                    statusText = ErpResources.PartiallyUsed;
                    break;
                case InvoiceReturnStatus.FullyUsed:
                    backgroundColor = SuccessBg;
                    fontColor = SuccessColor;
                    statusText = ErpResources.FullyUsed;
                    break;
                default:
                    backgroundColor = "#FFF4E5";
                    fontColor = "#FF8F00";
                    statusText = "-";
                    break;
            }

            c.Background(backgroundColor)
             .Padding(3).PaddingHorizontal(8)
             .Text(statusText)
             .Bold()
             .FontSize(9)
             .FontColor(fontColor);
        }

        private void ComposeSummaryBox(IContainer c)
        {
            var pr = _model.PurchaseReturn;

            c.Column(col =>
            {
                col.Spacing(4);

                SummaryLine(col, ErpResources.SubTotal, pr.SubTotal.ToString("0.00"));
                SummaryLine(col, ErpResources.TotalTax, pr.TotalTax.ToString("0.00"));
                SummaryLine(col, ErpResources.TotalDiscount, pr.TotalDiscount.ToString("0.00"));

                col.Item().LineHorizontal(1);

                SummaryLine(col, ErpResources.NetTotal, pr.NetTotal.ToString("0.00"), true);
            });
        }

        private void SummaryLine(ColumnDescriptor col, string label, string value, bool bold = false)
        {
            col.Item().Row(r =>
            {
                var l = r.RelativeItem().Text(label + ":");
                var v = r.AutoItem().Text(value);

                if (bold)
                {
                    l.Bold();
                    v.Bold();
                }
            });
        }

        // ================= USAGES =================
        private void ComposeUsagesTable(IContainer c)
        {
            c.Column(col =>
            {
                col.Item().Text(ErpResources.UsageHistory ?? "Usages")
                    .Bold().FontSize(11).FontColor(Primary);

                foreach (var u in _model.Usages!)
                {
                    var usageTypeText = u.UsageType == InvoiceReturnUsageType.ApplyToInvoice
                        ? ErpResources.ShortUsageApplied
                        : ErpResources.RefundedFromSupplier;

                    col.Item().PaddingTop(3).Row(row =>
                    {
                        row.RelativeItem().Text(usageTypeText).FontColor(TextSecondary).FontSize(9);
                        row.RelativeItem().Text(u.UsedDate.ToString("yyyy-MM-dd")).FontColor(TextSecondary).FontSize(9);
                        row.AutoItem().Text(u.UsedAmount.ToString("0.00")).Bold().FontSize(9);
                    });
                }
            });
        }

        // ================= FOOTER =================
        private void ComposeFooter(IContainer c)
        {
            c.Column(col =>
            {
                col.Item().LineHorizontal(1);


                col.Item().AlignCenter()
                    .Text(ErpResources.ThankYouMessage)
                    .FontColor(TextSecondary);
            });
        }
    }
}