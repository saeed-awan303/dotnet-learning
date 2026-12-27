using InvoicePanel.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace InvoicePanel.Services
{
    public class InvoicePdfService
    {
        public byte[] GenerateInvoicePdf(Invoice invoice)
        {
            var document = Document.Create(container =>
            {
                container.Page(page=>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x=>x.FontSize(10).FontFamily(Fonts.Arial));

                    page.Header().Row(row=>
                    {
                        row.RelativeItem().Column(col=>
                        {
                            col.Item().Text("INVOICE").FontSize(24).SemiBold().FontColor(Colors.Blue.Medium);
                            col.Item().Text($"Invoice #: {invoice.InvoiceNumber}").SemiBold();
                            col.Item().Text($"Date: { invoice.InvoiceDate: dd MMM yyyy}");
                            col.Item().Text($"Due Date: {invoice.DueDate:dd MMM yyyy}");
   
                        });   
                        row.RelativeItem().AlignRight().Column(col=>
                        {
                            col.Item().Text("Bill To:").FontSize(12).SemiBold();
                            col.Item().Text(invoice.Customer?.Name ?? "").Bold();
                            if(!string.IsNullOrEmpty(invoice.Customer?.Email))
                                col.Item().Text(invoice.Customer.Email);
                            if(!string.IsNullOrEmpty(invoice.Customer?.Phone))
                                col.Item().Text(invoice.Customer.Phone);
                            if(!string.IsNullOrEmpty(invoice.Customer?.Address))
                                col.Item().Text(invoice.Customer.Address);
                        });
                    });
                    page.Content().PaddingVertical(20).Column(col=>
                    {
                        col.Item().Table(table=>
                        {
                            table.ColumnsDefinition(columns=>
                            {
                                columns.ConstantColumn(30);
                                columns.RelativeColumn(4);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                            });
                            
                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("#").SemiBold();
                                header.Cell().Element(CellStyle).Text("Description").SemiBold();
                                header.Cell().Element(CellStyle).AlignCenter().Text("Qty").SemiBold();
                                header.Cell().Element(CellStyle).AlignRight().Text("Unit Price").SemiBold();
                                header.Cell().Element(CellStyle).AlignRight().Text("Total").SemiBold();

                                static IContainer CellStyle(IContainer container) =>
                                    container.Background(Colors.Grey.Lighten3).Padding(6).BorderBottom(1).BorderColor(Colors.Grey.Medium);

                            });

                            int index =1;
                            foreach (var item in invoice.Items)
                            {
                                table.Cell().Element(RowStyle).Text((index++).ToString());
                                table.Cell().Element(RowStyle).Text(item.Description);
                                table.Cell().Element(RowStyle).AlignCenter().Text(item.Quantity.ToString());
                                table.Cell().Element(RowStyle).AlignRight().Text(item.UnitPrice.ToString("N2"));
                                table.Cell().Element(RowStyle).AlignRight().Text(item.Total.ToString("N2"));

                                static IContainer RowStyle(IContainer container) =>
                                    container.Padding(6).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
                            }
                        });

                        col.Item().AlignRight().PaddingTop(15).Width(200).Column(totals =>
                        {
                            totals.Item().Row(r=>
                            {
                               r.RelativeItem().Text("Sub Total:");
                               r.RelativeItem().AlignRight().Text(invoice.SubTotal.ToString("N2")); 
                            });

                            totals.Item().Row(r=>
                            {
                                r.RelativeItem().Text("Tax:");
                                r.RelativeItem().AlignRight().Text(invoice.TaxAmount.ToString("N2"));
                            });

                            totals.Item().Row(r =>
                            {
                                r.RelativeItem().Text("Discount:");
                                r.RelativeItem().AlignRight().Text($"-{invoice.Discount:N2}");   
                            });

                            totals.Item().PaddingTop(5).BorderTop(1).BorderColor(Colors.Black).Row(r=>
                            {
                                r.RelativeItem().Text("Grand Total:").FontSize(12).Bold();
                                r.RelativeItem().AlignRight().Text(invoice.GrandTotal.ToString("N2")).FontSize(12).Bold().FontColor(Colors.Blue.Medium);
                            });
                        });

                        if(!string.IsNullOrEmpty(invoice.Notes))
                        {
                            col.Item().PaddingTop(25).Column(notes=>
                            {
                                notes.Item().Text("Notes:").SemiBold();
                                notes.Item().Text(invoice.Notes).FontColor(Colors.Grey.Darken1);
                            });
                        }
                    });

                    page.Footer().AlignCenter().Text(x=>
                    {
                        x.Span("Thank you for your business! | Page ");
                        x.CurrentPageNumber();
                    });
                });
            });  

            return document.GeneratePdf(); 
        }
    }    
}