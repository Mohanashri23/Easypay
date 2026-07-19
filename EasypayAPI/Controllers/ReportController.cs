using Asp.Versioning;
using EasypayAPI.Data;
using EasypayAPI.DTOs;
using EasypayAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace EasypayAPI.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize(Roles = "Admin")]
    public class ReportsController : ControllerBase
    {
        private readonly EasypayDbContext _context;

        public ReportsController(
            EasypayDbContext context)
        {
            _context = context;
            QuestPDF.Settings.License =
                QuestPDF.Infrastructure.LicenseType.Community;
        }

        // GET: api/v1/reports
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] PaginationDto pagination)
        {
            try
            {
                var query = _context.ComplianceReports
                    .Include(r => r.User)
                    .OrderByDescending(r => r.GeneratedAt);

                var totalRecords = await query
                    .CountAsync();
                var totalPages = (int)Math.Ceiling(
                    totalRecords /
                    (double)pagination.PageSize);

                var reports = await query
                    .Skip((pagination.PageNumber - 1)
                        * pagination.PageSize)
                    .Take(pagination.PageSize)
                    .Select(r => new
                    {
                        r.ReportId,
                        r.ReportName,
                        r.ReportType,
                        r.Month,
                        r.Year,
                        GeneratedBy = r.User != null ?
                            r.User.Username : "Unknown",
                        r.GeneratedAt,
                        r.FilePath
                    })
                    .ToListAsync();

                return Ok(new
                {
                    data = reports,
                    pageNumber = pagination.PageNumber,
                    pageSize = pagination.PageSize,
                    totalPages = totalPages,
                    totalRecords = totalRecords
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to get reports",
                    error = ex.Message
                });
            }
        }

        // POST: api/v1/reports/generate
        [HttpPost("generate")]
        public async Task<IActionResult> Generate(
            [FromBody] GenerateReportDto dto)
        {
            try
            {
                var monthName = !string.IsNullOrEmpty(dto.Month) ?
                    new DateTime(2026,
                        int.Parse(dto.Month), 1)
                        .ToString("MMMM") :
                    "All";

                var reportName = dto.ReportType +
                    " Report - " + monthName +
                    " " + dto.Year;

                var report = new ComplianceReport
                {
                    ReportName = reportName,
                    ReportType = dto.ReportType,
                    Month = !string.IsNullOrEmpty(dto.Month) ?
                        int.Parse(dto.Month) : null,
                    Year = !string.IsNullOrEmpty(dto.Year) ?
                        int.Parse(dto.Year) : null,
                    GeneratedBy = 1,
                    GeneratedAt = DateTime.Now,
                    FilePath = null
                };

                _context.ComplianceReports.Add(report);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Report generated successfully",
                    reportId = report.ReportId,
                    reportName = report.ReportName
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to generate report",
                    error = ex.Message
                });
            }
        }

        // GET: api/v1/reports/{id}/download
        [HttpGet("{id}/download")]
        public async Task<IActionResult> Download(int id)
        {
            try
            {
                var report = await _context.ComplianceReports
                    .FirstOrDefaultAsync(r => r.ReportId == id);

                if (report == null)
                    return NotFound(new
                    {
                        message = "Report not found"
                    });

                // Pull real payroll data for this month/year
                var payrolls = await _context.Payrolls
                    .Include(p => p.Employee)
                    .Where(p =>
                        (report.Month == null || p.Month == report.Month) &&
                        (report.Year == null || p.Year == report.Year))
                    .ToListAsync();

                var totalTax = payrolls.Sum(p => p.TaxDeduction);
                var totalPF = payrolls.Sum(p => p.PFDeduction);
                var totalGross = payrolls.Sum(p => p.GrossSalary);
                var totalNet = payrolls.Sum(p => p.NetSalary);
                var employeeCount = payrolls.Select(p => p.EmployeeId).Distinct().Count();

                var pdfBytes = QuestPDF.Fluent.Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Margin(40);
                        page.Size(PageSizes.A4);

                        page.Header().Column(col =>
                        {
                            col.Item().Text("EASYPAY")
                                .FontSize(22).Bold()
                                .FontColor(QuestPDF.Helpers.Colors.Blue.Darken3);
                            col.Item().Text(report.ReportName)
                                .FontSize(14).FontColor(QuestPDF.Helpers.Colors.Grey.Darken1);
                            col.Item().PaddingTop(5).LineHorizontal(1)
                                .LineColor(QuestPDF.Helpers.Colors.Grey.Lighten1);
                        });

                        page.Content().PaddingVertical(20).Column(col =>
                        {
                            col.Spacing(8);

                            col.Item().Text($"Report Type: {report.ReportType}").FontSize(11);
                            col.Item().Text($"Period: {(report.Month != null ? new DateTime(2026, report.Month.Value, 1).ToString("MMMM") : "All")} {report.Year}").FontSize(11);
                            col.Item().Text($"Generated On: {report.GeneratedAt:dd MMM yyyy, hh:mm tt}").FontSize(11);
                            col.Item().Text($"Total Employees Covered: {employeeCount}").FontSize(11);

                            col.Item().PaddingTop(15).Text("Summary").FontSize(13).Bold();

                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(c =>
                                {
                                    c.RelativeColumn();
                                    c.RelativeColumn();
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Background(QuestPDF.Helpers.Colors.Blue.Darken3)
                                        .Padding(6).Text("Metric").FontColor(QuestPDF.Helpers.Colors.White).Bold();
                                    header.Cell().Background(QuestPDF.Helpers.Colors.Blue.Darken3)
                                        .Padding(6).Text("Amount (Rs.)").FontColor(QuestPDF.Helpers.Colors.White).Bold();
                                });

                                table.Cell().Padding(6).Text("Total Gross Salary");
                                table.Cell().Padding(6).Text(totalGross.ToString("N2"));

                                table.Cell().Padding(6).Text("Total PF Deducted");
                                table.Cell().Padding(6).Text(totalPF.ToString("N2"));

                                table.Cell().Padding(6).Text("Total Tax Deducted");
                                table.Cell().Padding(6).Text(totalTax.ToString("N2"));

                                table.Cell().Padding(6).Text("Total Net Salary Paid");
                                table.Cell().Padding(6).Text(totalNet.ToString("N2"));
                            });

                            col.Item().PaddingTop(20).Text("Employee-wise Breakdown").FontSize(13).Bold();

                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(c =>
                                {
                                    c.RelativeColumn(2);
                                    c.RelativeColumn();
                                    c.RelativeColumn();
                                    c.RelativeColumn();
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2)
                                        .Padding(5).Text("Employee").Bold().FontSize(9);
                                    header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2)
                                        .Padding(5).Text("Gross").Bold().FontSize(9);
                                    header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2)
                                        .Padding(5).Text("Tax").Bold().FontSize(9);
                                    header.Cell().Background(QuestPDF.Helpers.Colors.Grey.Lighten2)
                                        .Padding(5).Text("Net").Bold().FontSize(9);
                                });

                                if (payrolls.Count == 0)
                                {
                                    table.Cell().ColumnSpan(4).Padding(8)
                                        .Text("No payroll records found for this period.")
                                        .FontSize(9).FontColor(QuestPDF.Helpers.Colors.Grey.Darken1);
                                }
                                else
                                {
                                    foreach (var p in payrolls)
                                    {
                                        table.Cell().Padding(5).Text(
                                            (p.Employee != null ?
                                                p.Employee.FirstName + " " + p.Employee.LastName :
                                                "Unknown")).FontSize(9);
                                        table.Cell().Padding(5).Text(p.GrossSalary.ToString("N2")).FontSize(9);
                                        table.Cell().Padding(5).Text(p.TaxDeduction.ToString("N2")).FontSize(9);
                                        table.Cell().Padding(5).Text(p.NetSalary.ToString("N2")).FontSize(9);
                                    }
                                }
                            });
                        });

                        page.Footer().AlignCenter().Text(text =>
                        {
                            text.Span("Generated by Easypay Payroll Management System - For internal compliance use only")
                                .FontSize(8).FontColor(QuestPDF.Helpers.Colors.Grey.Darken1);
                        });
                    });
                }).GeneratePdf();

                var fileName = report.ReportName.Replace(" ", "_") + ".pdf";

                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to download report",
                    error = ex.Message
                });
            }
        }
    }
}