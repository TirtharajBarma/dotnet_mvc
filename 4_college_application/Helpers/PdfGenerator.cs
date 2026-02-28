using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using form.Models;

namespace _4_college_application.Helpers;

public class PdfGenerator
{
    public static byte[] GenerateStudentPdf(Student student, string? photoPath)
    {
        // Set QuestPDF license (required for free usage)
        QuestPDF.Settings.License = LicenseType.Community;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                page.Header()
                    .Height(80)
                    .Background(Colors.Cyan.Lighten2)
                    .Padding(15)
                    .AlignCenter()
                    .Text("STUDENT DETAILS REPORT")
                    .FontSize(24)
                    .Bold()
                    .FontColor(Colors.Grey.Darken4);

                page.Content()
                    .PaddingVertical(20)
                    .Column(column =>
                    {
                        column.Spacing(15);

                        // Personal Information Section with Photo on Right
                        column.Item().Text("Personal Information")
                            .FontSize(16)
                            .Bold()
                            .FontColor(Colors.Cyan.Darken2);

                        column.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                        // Two-column layout: Personal Info (left) + Photo (right)
                        column.Item().Row(mainRow =>
                        {
                            // Left side - Personal Information
                            mainRow.RelativeItem(3).PaddingLeft(10).Column(personalColumn =>
                            {
                                personalColumn.Spacing(8);
                                
                                personalColumn.Item().Row(row =>
                                {
                                    row.RelativeItem().Text(text =>
                                    {
                                        text.Span("Student ID: ").Bold();
                                        text.Span(student.Id.ToString());
                                    });
                                });

                                personalColumn.Item().Row(row =>
                                {
                                    row.RelativeItem().Text(text =>
                                    {
                                        text.Span("Name: ").Bold();
                                        text.Span(student.Name ?? "N/A");
                                    });
                                });

                                personalColumn.Item().Row(row =>
                                {
                                    row.RelativeItem().Text(text =>
                                    {
                                        text.Span("Date of Birth: ").Bold();
                                        text.Span(student.Dob ?? "N/A");
                                    });
                                });

                                personalColumn.Item().Row(row =>
                                {
                                    row.RelativeItem().Text(text =>
                                    {
                                        text.Span("Gender: ").Bold();
                                        text.Span(student.Gender ?? "N/A");
                                    });
                                });

                                personalColumn.Item().Row(row =>
                                {
                                    row.RelativeItem().Text(text =>
                                    {
                                        text.Span("Phone Number: ").Bold();
                                        text.Span(student.PhoneNo.ToString());
                                    });
                                });

                                personalColumn.Item().Row(row =>
                                {
                                    row.RelativeItem().Text(text =>
                                    {
                                        text.Span("Address: ").Bold();
                                        text.Span(student.Address ?? "N/A");
                                    });
                                });

                                personalColumn.Item().Row(row =>
                                {
                                    row.RelativeItem().Text(text =>
                                    {
                                        text.Span("Pin Code: ").Bold();
                                        text.Span(student.PinCode.ToString());
                                    });
                                });
                            });

                            // Right side - Photo
                            mainRow.RelativeItem(2).PaddingLeft(20).AlignTop().Column(photoColumn =>
                            {
                                if (!string.IsNullOrEmpty(photoPath) && File.Exists(photoPath))
                                {
                                    photoColumn.Item()
                                        .AlignRight()
                                        .Width(160)
                                        .Height(160)
                                        .Border(2)
                                        .BorderColor(Colors.Grey.Lighten2)
                                        .Image(photoPath);
                                }
                            });
                        });

                        // Academic Information Section
                        column.Item().PaddingTop(10).Text("Academic Information")
                            .FontSize(16)
                            .Bold()
                            .FontColor(Colors.Cyan.Darken2);

                        column.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                        column.Item().PaddingLeft(10).Column(academicColumn =>
                        {
                            academicColumn.Item().Row(row =>
                            {
                                row.RelativeItem().Text(text =>
                                {
                                    text.Span("Department: ").Bold();
                                    text.Span(student.Department ?? "N/A");
                                });
                            });

                            academicColumn.Item().Row(row =>
                            {
                                row.RelativeItem().Text(text =>
                                {
                                    text.Span("Grade: ").Bold();
                                    var gradeColor = student.Grade?.ToUpper() == "FIRST" ? Colors.Green.Darken1 :
                                                    student.Grade?.ToUpper() == "SECOND" ? Colors.Orange.Darken1 :
                                                    Colors.Red.Darken1;
                                    text.Span(student.Grade ?? "N/A").FontColor(gradeColor).Bold();
                                });
                            });
                        });

                        // Marks Table
                        column.Item().PaddingTop(10).Text("Subject Marks")
                            .FontSize(14)
                            .Bold()
                            .FontColor(Colors.Grey.Darken3);

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1);
                            });

                            // Header
                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Cyan.Lighten3)
                                    .Padding(5)
                                    .Text("Subject").Bold();

                                header.Cell().Background(Colors.Cyan.Lighten3)
                                    .Padding(5)
                                    .Text("Marks").Bold();
                            });

                            // Rows
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                                .Padding(5).Text("Subject 1");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                                .Padding(5).Text(student.M1.ToString());

                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                                .Padding(5).Text("Subject 2");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                                .Padding(5).Text(student.M2.ToString());

                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                                .Padding(5).Text("Subject 3");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                                .Padding(5).Text(student.M3.ToString());

                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                                .Padding(5).Text("Subject 4");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                                .Padding(5).Text(student.M4.ToString());

                            // Total
                            table.Cell().Background(Colors.Grey.Lighten3)
                                .Padding(5).Text("Total").Bold();
                            table.Cell().Background(Colors.Grey.Lighten3)
                                .Padding(5).Text((student.M1 + student.M2 + student.M3 + student.M4).ToString()).Bold();
                        });
                    });

                page.Footer()
                    .Height(30)
                    .AlignCenter()
                    .Text($"Generated on: {DateTime.Now:dd/MM/yyyy HH:mm}")
                    .FontSize(9)
                    .FontColor(Colors.Grey.Medium);
            });
        });

        return document.GeneratePdf();
    }
}
