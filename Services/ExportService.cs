using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using CommunityToolkit.Maui.Storage;
using MindFlow.Models;
using System.Text;

namespace MindFlow.Services;

public class ExportService
{
    private readonly IFileSaver _fileSaver;

    public ExportService()
    {
        _fileSaver = FileSaver.Default;
    }

    public async Task<bool> ExportToPdfAsync(List<JournalEntry> entries, string defaultFileName)
    {
        try
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(QuestPDF.Helpers.PageSizes.A4);
                    page.Margin(1, QuestPDF.Infrastructure.Unit.Centimetre);
                    page.PageColor(QuestPDF.Helpers.Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12).FontFamily(QuestPDF.Helpers.Fonts.Verdana));

                    page.Header().Text("My Journal Export")
                        .SemiBold().FontSize(20).FontColor(QuestPDF.Helpers.Colors.Blue.Medium);

                    page.Content().PaddingVertical(1, Unit.Centimetre).Column(x =>
                    {
                        x.Spacing(20);

                        foreach (var entry in entries)
                        {
                            x.Item().Column(column =>
                            {
                                column.Spacing(5);
                                column.Item().Row(row =>
                                {
                                    row.RelativeItem().Text($"{entry.CreatedAt.ToShortDateString()} - {entry.Title}").Bold().FontSize(14);
                                    row.ConstantItem(100).AlignRight().Text(entry.PrimaryMood).Italic().FontSize(10).FontColor(QuestPDF.Helpers.Colors.Grey.Medium);
                                });

                                if (entry.TagList.Any())
                                {
                                    column.Item().Text($"Tags: {string.Join(", ", entry.TagList)}").FontSize(10).FontColor(QuestPDF.Helpers.Colors.Blue.Accent3);
                                }

                                column.Item().PaddingTop(5).Text(StripMarkdown(entry.Content));
                                column.Item().PaddingTop(10).LineHorizontal(1).LineColor(QuestPDF.Helpers.Colors.Grey.Lighten2);
                            });
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                    });
                });
            });

            using var stream = new MemoryStream();
            document.GeneratePdf(stream);
            stream.Position = 0;

            var result = await _fileSaver.SaveAsync(defaultFileName, stream, CancellationToken.None);
            
            return result.IsSuccessful;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private string StripMarkdown(string markdown)
    {
        if (string.IsNullOrEmpty(markdown)) return string.Empty;

        // Basic stripping of common markdown symbols to keep the PDF output clean
        var clean = markdown;
        clean = System.Text.RegularExpressions.Regex.Replace(clean, @"(#+)\s*", ""); // Headers
        clean = System.Text.RegularExpressions.Regex.Replace(clean, @"(\*\*|__)(.*?)\1", "$2"); // Bold
        clean = System.Text.RegularExpressions.Regex.Replace(clean, @"(\*|_)(.*?)\1", "$2"); // Italic
        clean = System.Text.RegularExpressions.Regex.Replace(clean, @"`(.+?)`", "$1"); // Inline code
        clean = System.Text.RegularExpressions.Regex.Replace(clean, @"\[(.+?)\]\(.+?\)", "$1"); // Links
        clean = System.Text.RegularExpressions.Regex.Replace(clean, @"^-\s+", "• ", System.Text.RegularExpressions.RegexOptions.Multiline); // Unordered lists
        clean = System.Text.RegularExpressions.Regex.Replace(clean, @"^\d+\.\s+", "• ", System.Text.RegularExpressions.RegexOptions.Multiline); // Ordered lists
        clean = System.Text.RegularExpressions.Regex.Replace(clean, @"^>\s+", "“ ", System.Text.RegularExpressions.RegexOptions.Multiline); // Quotes
        
        return clean;
    }
}
