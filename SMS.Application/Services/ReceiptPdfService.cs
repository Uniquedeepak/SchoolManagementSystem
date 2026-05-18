using QRCoder;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace SMS.Application.Services
{
    public class ReceiptPdfService
    {
        public byte[] Generate(string receiptNo, string student, decimal amount)
        {
            var qrImage = GenerateQr(receiptNo);

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(25);

                    // ================= HEADER =================
                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("SCHOOL MANAGEMENT SYSTEM")
                                .FontSize(18).Bold();

                            col.Item().Text("Fee Receipt")
                                .FontSize(14);
                        });

                        row.ConstantItem(80).Image(qrImage);
                    });

                    // ================= CONTENT =================
                    page.Content().Column(col =>
                    {
                        col.Spacing(8);

                        col.Item().Text($"Receipt No: {receiptNo}");
                        col.Item().Text($"Student Name: {student}");
                        col.Item().Text($"Amount Paid: ₹{amount}");

                        col.Item().PaddingTop(15)
                            .Text("This is a computer generated receipt and does not require signature.")
                            .FontSize(10);
                    });

                    // ================= FOOTER =================
                    page.Footer().AlignCenter().Text("Thank you for your payment");
                });
            });

            return document.GeneratePdf();
        }

        private byte[] GenerateQr(string receiptNo)
        {
            using var generator = new QRCodeGenerator();
            var data = generator.CreateQrCode(receiptNo, QRCodeGenerator.ECCLevel.Q);
            var qr = new PngByteQRCode(data);
            return qr.GetGraphic(10);
        }
    }
}