using UglyToad.PdfPig;

namespace SidieneApi.Helpers
{
    public static class PdfParserHelper
    {
        public static async Task<string> ExtractTextFromPdf(IFormFile file)
        {
            using var stream = file.OpenReadStream();
            using var pdf = PdfDocument.Open(stream);
            var text = string.Empty;
            foreach (var page in pdf.GetPages())
            {
                text += page.Text;
            }
            return text;
        }
    }
}