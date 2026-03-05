using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using DocumentFormat.OpenXml.Packaging;

namespace CVResumeScreeningApp.Services
{
    public class CVParserService
    {
        public string ExtractText(string path)
        {
            if (path.EndsWith(".pdf"))
                return ExtractPdf(path);

            if (path.EndsWith(".docx"))
                return ExtractDocx(path);

            return "";
        }

        private string ExtractPdf(string path)
        {
            string text = "";

            using (PdfDocument pdfDoc = new PdfDocument(new PdfReader(path)))
            {
                for (int i = 1; i <= pdfDoc.GetNumberOfPages(); i++)
                {
                    text += PdfTextExtractor.GetTextFromPage(pdfDoc.GetPage(i));
                }
            }

            return text;
        }

        private string ExtractDocx(string path)
        {
            using (WordprocessingDocument doc =
                   WordprocessingDocument.Open(path, false))
            {
                return doc.MainDocumentPart.Document.Body.InnerText;
            }
        }
    }
}