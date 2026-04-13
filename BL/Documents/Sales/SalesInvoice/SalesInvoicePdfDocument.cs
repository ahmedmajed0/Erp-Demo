using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Resources;
using Resources.Enumerations;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Sales.SalesInvoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Documents.Sales.SalesInvoice
{
    public class SalesInvoicePdfDocument : IDocument
    {
        private readonly SalesInvoicePreviewDto _model;
        private readonly bool _isArabic;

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

        public SalesInvoicePdfDocument(SalesInvoicePreviewDto model)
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

                if (_isArabic) page.ContentFromRightToLeft();
                else page.ContentFromLeftToRight();

                page.DefaultTextStyle(s =>
                    s.FontFamily("Segoe UI").FontSize(10).FontColor(TextPrimary));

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
                row.RelativeItem().Column(col =>
                {
                    col.Spacing(4);
                    col.Item().Row(r =>
                    {
                        r.AutoItem()
                         .Text(ErpResources.SalesInvoice + " " + _model.Invoice.ReferenceCode)
                         .Bold().FontSize(15).FontColor(Primary);

                        r.ConstantItem(10);
                        r.AutoItem().Element(StatusBadge);
                    });

                    col.Item().Text($"{ErpResources.IssueDate}: {_model.Invoice.IssueDate:yyyy-MM-dd}").FontColor(TextSecondary);
                    col.Item().Text($"{ErpResources.DueDate}: {_model.Invoice.DueDate:yyyy-MM-dd}").FontColor(TextSecondary);
                });

                row.AutoItem().Height(60).Element(logo =>
                {
                    var logoPath = _model.Invoice.OrganizationImagePath;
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
            var status = (int)_model.Invoice.Status;
            string backgroundColor, fontColor;
            switch (status)
            {
                case 1: backgroundColor = DraftBg; fontColor = DraftColor; break;
                case 2: backgroundColor = SuccessBg; fontColor = SuccessColor; break;
                case 3: backgroundColor = DangerBg; fontColor = DangerColor; break;
                default: backgroundColor = DangerBg; fontColor = DangerColor; break;
            }

            c.Background(backgroundColor).Padding(3).PaddingHorizontal(8)
             .Text(_model.Invoice.StatusText ?? "-").Bold().FontSize(9).FontColor(fontColor);
        }

        // ================= SECTIONS =================
        private void ComposeOrganizationSection(IContainer c)
        {
            ComposeSection(c, ErpResources.OrganizationInformation, col =>
            {
                ComposeField(col, FormResources.Name, _model.Invoice.OrganizationName);
                ComposeField(col, ErpResources.CommercialRegistrationNo, _model.Invoice.CommercialRegistrationNo);
                ComposeField(col, ErpResources.VATNumber, _model.Invoice.OrganizationVATNumber);
                ComposeField(col, ErpResources.District, _model.Invoice.OrganizationDistrict);
            });
        }

        private void ComposeSupplierSection(IContainer c)
        {
            ComposeSection(c, ErpResources.CustomerInformation, col =>
            {
                ComposeField(col, FormResources.Name, _model.Invoice.CustomerName);
                ComposeField(col, ErpResources.Phone, _model.Invoice.CustomerPhone);
                ComposeField(col, ErpResources.Email, _model.Invoice.CustomerEmail);
                ComposeField(col, ErpResources.VATNumber, _model.Invoice.CustomerVATNumber);
            });
        }

        private void ComposeSection(IContainer c, string title, Action<ColumnDescriptor> content)
        {
            c.Border(1).BorderColor(BorderColor).Background("#FFFFFF").Padding(10).Column(col =>
            {
                col.Spacing(6);
                col.Item().Text(title).Bold().FontSize(11).FontColor("#000000");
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
                    cols.ConstantColumn(25);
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
                        var t = center ? cell.AlignCenter().Text(text) : cell.Text(text);
                        t.Bold().FontSize(10).FontColor(TextPrimary);
                    }

                    HCell("#", true);
                    HCell(ErpResources.Product);
                    HCell(ErpResources.Quantity, true);
                    HCell(ErpResources.UnitPrice, true);
                    HCell(ErpResources.Discount, true);
                    HCell(ErpResources.Tax, true);
                    HCell(ErpResources.NetTotal, true);
                });

                for (var i = 0; i < _model.Items.Count; i++)
                {
                    var item = _model.Items[i];
                    table.Cell().PaddingVertical(6).PaddingHorizontal(8).AlignCenter().Text((i + 1).ToString());
                    table.Cell().PaddingVertical(6).PaddingHorizontal(8).Text(item.ProductName);
                    table.Cell().PaddingVertical(6).PaddingHorizontal(8).AlignCenter().Text($"{item.Quantity} {item.UnitOfMeasure}");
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
                col.Item().LineHorizontal(1).LineColor(BorderColor);
                col.Item().PaddingTop(5).Row(row =>
                {
                    // Notes
                    row.RelativeItem().Column(left =>
                    {
                        if (!string.IsNullOrWhiteSpace(_model.Invoice.Notes))
                        {
                            left.Item().Text(FormResources.Notes + ":").FontColor(TextSecondary);
                            left.Item().Text(_model.Invoice.Notes).FontColor(TextSecondary);
                        }
                    });

                    // Summary
                    row.AutoItem().Width(250).Column(right =>
                    {
                        right.Item().Element(ComposeSummaryBox);

                        // Payments
                        var hasPayments = (_model.CustomerPayments?.Any() ?? false)
                                       || (_model.SalesReturnUsages?.Any() ?? false);

                        if (hasPayments)
                            right.Item().PaddingTop(10).Element(ComposePaymentsSection);

                        // Remaining
                        right.Item().PaddingTop(10).Element(ComposeRemainingBadge);
                    });
                });
            });
        }

        private void ComposeSummaryBox(IContainer c)
        {
            c.Column(col =>
            {
                col.Spacing(4);
                SummaryLine(col, ErpResources.SubTotal, _model.Invoice.SubTotal.ToString("0.00"));
                SummaryLine(col, ErpResources.TotalDiscount, _model.Invoice.TotalDiscount.ToString("0.00"));
                SummaryLine(col, ErpResources.TotalTax, _model.Invoice.TotalTax.ToString("0.00"));
                col.Item().LineHorizontal(1);
                SummaryLine(col, ErpResources.NetTotal, _model.Invoice.NetTotal.ToString("0.00"), true);
            });
        }

        private void ComposePaymentsSection(IContainer c)
        {
            c.Column(col =>
            {
                col.Spacing(3);
                col.Item().Text(ErpResources.Payments).Bold().FontSize(10);

                if (_model.CustomerPayments?.Any() ?? false)
                {
                    foreach (var p in _model.CustomerPayments)
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(left =>
                            {
                                left.Item().Text(ErpResources.PaymentToSupplier).FontSize(8).FontColor(TextSecondary);
                                left.Item().Text($"{p.AccountName} - {p.PaymentDate:yyyy-MM-dd}").FontSize(8).FontColor(TextSecondary);
                            });
                            row.AutoItem().Text(p.PaidAmount.ToString("0.00")).FontSize(9).Bold();
                        });
                    }
                }

                if (_model.SalesReturnUsages?.Any() ?? false)
                {
                    foreach (var u in _model.SalesReturnUsages)
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(left =>
                            {
                                left.Item().Text(ErpResources.SalesReturns).FontSize(8).FontColor(TextSecondary);
                                left.Item().Text(u.UsedDate.ToString("yyyy-MM-dd")).FontSize(8).FontColor(TextSecondary);
                            });
                            row.AutoItem().Text(u.UsedAmount.ToString("0.00")).FontSize(9).Bold();
                        });
                    }
                }
            });
        }

        private void ComposeRemainingBadge(IContainer c)
        {
            var remaining = _model.Invoice.RemainingAmountToPay;
            var net = _model.Invoice.NetTotal;

            string bg, fg;
            string statusText;

            if (remaining == 0)
            {
                bg = SuccessBg; fg = SuccessColor;
                statusText = ErpResources.FullyPaid ?? "Fully Paid";
            }
            else if (remaining < net)
            {
                bg = WarningBg; fg = WarningColor;
                statusText = ErpResources.PartiallyPaid ?? "Partially Paid";
            }
            else
            {
                bg = DangerBg; fg = DangerColor;
                statusText = ErpResources.Unpaid ?? "Unpaid";
            }

            c.Background(bg).Padding(8).Row(row =>
            {
                row.RelativeItem().Text(ErpResources.AmountDue + ":").Bold().FontColor(fg);
                row.AutoItem().Text(remaining.ToString("0.00")).Bold().FontColor(fg);
            });
        }

        private void SummaryLine(ColumnDescriptor col, string label, string value, bool bold = false)
        {
            col.Item().Row(r =>
            {
                var l = r.RelativeItem().Text(label + ":");
                var v = r.AutoItem().Text(value);
                if (bold) { l.Bold(); v.Bold(); }
            });
        }

        // ================= FOOTER =================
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
