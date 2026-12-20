using System.Globalization;
using System.IO.Compression;
using System.Net;
using System.Text;
using CheckSumPro.Models;

namespace CheckSumPro.Services
{
    public static class ReportExportService
    {
        private static readonly string[] ComparisonHeaders =
        {
            "Status", "Hash Match", "File Name", "Previous File Name", "Extension",
            "File Size (Bytes)", "File Size", "Previous Size", "Size Change", "Last Modified", "Relative Path",
            "Details", "Current SHA-256", "Previous SHA-256", "MD5", "SHA-1", "SHA-512",
            "Created On", "Machine", "IP Address", "MAC Address", "Absolute Path"
        };

        private static readonly double[] ComparisonColWidths =
        {
            12, 12, 26, 24, 12,
            16, 14, 14, 14, 20, 36,
            44, 68, 68, 36, 44, 44,
            20, 18, 16, 20, 54
        };

        private static readonly string[] DuplicateHeaders =
        {
            "Group #", "Files In Group", "File Name", "Extension", "File Size (Bytes)",
            "File Size", "Reclaimable (Bytes)", "Reclaimable", "Last Modified",
            "Machine", "IP Address", "MAC Address", "Directory Path", "Relative Path", "SHA-256 Hash", "Absolute Path"
        };

        private static readonly double[] DuplicateColWidths =
        {
            10, 14, 28, 12, 18,
            14, 18, 14, 20,
            18, 16, 20, 40, 36, 68, 54
        };

        public static void ExportComparison(
            string outputPath,
            ScanComparisonResult result,
            IReadOnlyList<ScanComparisonRow> rows,
            string? filterDescription = null)
        {
            string ext = Path.GetExtension(outputPath).ToLowerInvariant();
            string title = $"SHA-256 Scan Report ({result.CurrentScan.StartedOn:yyyy-MM-dd HH:mm:ss})";
            string subtitle = result.PreviousScan != null
                ? $"Target: {result.CurrentScan.DisplayLabel}  |  Baseline: {result.PreviousScan.DisplayLabel}"
                : $"Target: {result.CurrentScan.DisplayLabel}  |  Baseline: None (first scan)";
            if (!string.IsNullOrWhiteSpace(filterDescription))
            {
                subtitle += $"  |  Filter: {filterDescription}";
            }

            var tableRows = rows.Select(r => new object?[]
            {
                r.Status,
                r.HashMatch,
                r.FileName,
                r.PreviousFileName,
                r.FileExtension,
                r.FileSize,
                r.FileSizeDisplay,
                r.PreviousFileSizeDisplay,
                r.SizeChangeDisplay,
                r.LastModifiedOn?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) ?? string.Empty,
                r.FileRelativePath,
                r.Details,
                r.CurrentHash,
                r.PreviousHash,
                r.Md5Hash ?? string.Empty,
                r.Sha1Hash ?? string.Empty,
                r.Sha512Hash ?? string.Empty,
                r.CreatedOn?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) ?? string.Empty,
                r.MachineName,
                r.IpAddress,
                r.MACAddress,
                r.FileAbsolutePath
            }).ToList();

            var rowStyles = rows.Select(r => r.Status switch
            {
                ComparisonStatus.Match => 2,
                ComparisonStatus.Mismatch => 3,
                ComparisonStatus.Renamed => 4,
                ComparisonStatus.New => 5,
                ComparisonStatus.Deleted => 6,
                ComparisonStatus.Moved => 7,
                _ => 0
            }).ToList();

            switch (ext)
            {
                case ".csv":
                    WriteCsv(outputPath, ComparisonHeaders, tableRows);
                    break;
                case ".xlsx":
                    WriteXlsx(outputPath, "Scan Report", ComparisonHeaders, ComparisonColWidths, tableRows, rowStyles);
                    break;
                case ".html":
                case ".htm":
                    WriteComparisonHtml(outputPath, title, subtitle, result, rows);
                    break;
                default:
                    throw new NotSupportedException($"Unsupported export format '{ext}'. Use .csv, .xlsx, or .html.");
            }
        }

        public static void ExportDuplicates(
            string outputPath,
            IReadOnlyList<DuplicateFileRow> rows,
            string scopeDescription)
        {
            string ext = Path.GetExtension(outputPath).ToLowerInvariant();
            var tableRows = rows.Select(r => new object?[]
            {
                r.GroupNumber,
                r.FileCountInGroup,
                r.FileName,
                r.FileExtension,
                r.FileSize,
                r.FileSizeDisplay,
                r.ReclaimableBytes,
                r.ReclaimableDisplay,
                r.LastModifiedOn?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) ?? string.Empty,
                r.MachineName,
                r.IpAddress,
                r.MACAddress,
                r.DirectoryPath,
                r.FileRelativePath,
                r.Hash,
                r.FileAbsolutePath
            }).ToList();

            var rowStyles = rows.Select(r => (r.GroupNumber % 2 == 0) ? 5 : 0).ToList();

            switch (ext)
            {
                case ".csv":
                    WriteCsv(outputPath, DuplicateHeaders, tableRows);
                    break;
                case ".xlsx":
                    WriteXlsx(outputPath, "Duplicate Files", DuplicateHeaders, DuplicateColWidths, tableRows, rowStyles);
                    break;
                case ".html":
                case ".htm":
                    WriteDuplicatesHtml(outputPath, scopeDescription, rows);
                    break;
                default:
                    throw new NotSupportedException($"Unsupported export format '{ext}'. Use .csv, .xlsx, or .html.");
            }
        }

        private static void WriteCsv(string outputPath, string[] headers, List<object?[]> rows)
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", headers.Select(CsvEscape)));
            foreach (var row in rows)
            {
                sb.AppendLine(string.Join(",", row.Select(v => CsvEscape(v?.ToString() ?? string.Empty))));
            }
            File.WriteAllText(outputPath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }

        private static string CsvEscape(string value)
        {
            if (value.Contains('"') || value.Contains(',') || value.Contains('\n') || value.Contains('\r'))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }
            return value;
        }

        private static void WriteComparisonHtml(
            string outputPath,
            string title,
            string subtitle,
            ScanComparisonResult result,
            IReadOnlyList<ScanComparisonRow> rows)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html><html lang=\"en\"><head><meta charset=\"utf-8\">");
            sb.AppendLine($"<title>{WebUtility.HtmlEncode(title)}</title>");
            sb.AppendLine("""
                <style>
                    body { font-family: 'Segoe UI', Arial, sans-serif; margin: 20px; color: #222; background: #fafafa; }
                    h1 { margin: 0 0 6px; font-size: 22px; }
                    .subtitle { color: #555; font-size: 13px; margin-bottom: 16px; }
                    .cards { display: flex; flex-wrap: wrap; gap: 10px; margin-bottom: 16px; }
                    .card { padding: 10px 16px; border-radius: 6px; font-weight: 600; font-size: 13px; border: 1px solid #ddd; background: #fff; }
                    .c-match { background: #e8f5e9; border-color: #a5d6a7; color: #1b5e20; }
                    .c-mismatch { background: #ffebee; border-color: #ef9a9a; color: #b71c1c; }
                    .c-renamed { background: #fff8e1; border-color: #ffe082; color: #e65100; }
                    .c-moved { background: #f3e5f5; border-color: #ce93d8; color: #6a1b9a; }
                    .c-new { background: #e3f2fd; border-color: #90caf9; color: #0d47a1; }
                    .c-deleted { background: #f0f0f0; border-color: #cfcfcf; color: #424242; }
                    table { width: 100%; border-collapse: collapse; background: #fff; font-size: 12px; }
                    th, td { border: 1px solid #e0e0e0; padding: 6px 8px; text-align: left; vertical-align: top; }
                    th { background: #263238; color: #fff; position: sticky; top: 0; white-space: nowrap; }
                    tr.match { background: #e8f5e9; }
                    tr.mismatch { background: #ffebee; }
                    tr.renamed { background: #fff8e1; }
                    tr.moved { background: #f3e5f5; }
                    tr.new { background: #e3f2fd; }
                    tr.deleted { background: #f0f0f0; color: #616161; }
                    .mono { font-family: Consolas, monospace; font-size: 11px; word-break: break-all; }
                    .badge { display: inline-block; padding: 2px 7px; border-radius: 4px; font-weight: 600; font-size: 11px; }
                </style></head><body>
                """);
            sb.AppendLine($"<h1>{WebUtility.HtmlEncode(title)}</h1>");
            sb.AppendLine($"<div class=\"subtitle\">{WebUtility.HtmlEncode(subtitle)} &bull; Generated {DateTime.Now:yyyy-MM-dd HH:mm:ss}</div>");
            sb.AppendLine("<div class=\"cards\">");
            sb.AppendLine($"<div class=\"card c-match\">Match: {result.MatchCount:N0}</div>");
            sb.AppendLine($"<div class=\"card c-mismatch\">Mismatch: {result.MismatchCount:N0}" +
                          (result.SilentCorruptionCount > 0 ? $" ({result.SilentCorruptionCount} possible silent corruption)" : string.Empty) +
                          "</div>");
            sb.AppendLine($"<div class=\"card c-renamed\">Renamed: {result.RenamedCount:N0}</div>");
            sb.AppendLine($"<div class=\"card c-moved\">Moved: {result.MovedCount:N0}</div>");
            sb.AppendLine($"<div class=\"card c-new\">New: {result.NewCount:N0}</div>");
            sb.AppendLine($"<div class=\"card c-deleted\">Deleted: {result.DeletedCount:N0}</div>");
            sb.AppendLine($"<div class=\"card\">Rows Exported: {rows.Count:N0}</div>");
            sb.AppendLine("</div>");

            sb.AppendLine("<table><thead><tr>");
            foreach (string header in ComparisonHeaders)
            {
                sb.AppendLine($"<th>{WebUtility.HtmlEncode(header)}</th>");
            }
            sb.AppendLine("</tr></thead><tbody>");

            foreach (var r in rows)
            {
                string cssClass = r.Status.ToLowerInvariant();
                sb.AppendLine($"<tr class=\"{cssClass}\">");
                sb.AppendLine($"<td><span class=\"badge\">{WebUtility.HtmlEncode(r.Status)}</span></td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.HashMatch)}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.FileName)}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.PreviousFileName)}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.FileExtension)}</td>");
                sb.AppendLine($"<td>{(r.FileSize.HasValue ? r.FileSize.Value.ToString("N0") : string.Empty)}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.FileSizeDisplay)}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.PreviousFileSizeDisplay)}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.SizeChangeDisplay)}</td>");
                sb.AppendLine($"<td>{r.LastModifiedOn?.ToString("yyyy-MM-dd HH:mm:ss")}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.FileRelativePath)}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.Details)}</td>");
                sb.AppendLine($"<td class=\"mono\">{WebUtility.HtmlEncode(r.CurrentHash)}</td>");
                sb.AppendLine($"<td class=\"mono\">{WebUtility.HtmlEncode(r.PreviousHash)}</td>");
                sb.AppendLine($"<td class=\"mono\">{WebUtility.HtmlEncode(r.Md5Hash ?? string.Empty)}</td>");
                sb.AppendLine($"<td class=\"mono\">{WebUtility.HtmlEncode(r.Sha1Hash ?? string.Empty)}</td>");
                sb.AppendLine($"<td class=\"mono\">{WebUtility.HtmlEncode(r.Sha512Hash ?? string.Empty)}</td>");
                sb.AppendLine($"<td>{r.CreatedOn?.ToString("yyyy-MM-dd HH:mm:ss")}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.MachineName)}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.IpAddress)}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.MACAddress)}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.FileAbsolutePath)}</td>");
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</tbody></table></body></html>");
            File.WriteAllText(outputPath, sb.ToString(), new UTF8Encoding(false));
        }

        private static void WriteDuplicatesHtml(
            string outputPath,
            string scopeDescription,
            IReadOnlyList<DuplicateFileRow> rows)
        {
            int groups = rows.Select(r => r.GroupNumber).Distinct().Count();
            long totalReclaimable = rows.GroupBy(r => r.GroupNumber).Sum(g => g.First().ReclaimableBytes);

            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html><html lang=\"en\"><head><meta charset=\"utf-8\">");
            sb.AppendLine("<title>Duplicate File Report</title>");
            sb.AppendLine("""
                <style>
                    body { font-family: 'Segoe UI', Arial, sans-serif; margin: 20px; color: #222; background: #fafafa; }
                    h1 { margin: 0 0 6px; font-size: 22px; }
                    .subtitle { color: #555; font-size: 13px; margin-bottom: 16px; }
                    table { width: 100%; border-collapse: collapse; background: #fff; font-size: 12px; }
                    th, td { border: 1px solid #e0e0e0; padding: 6px 8px; text-align: left; }
                    th { background: #263238; color: #fff; position: sticky; top: 0; }
                    tr.alt { background: #e3f2fd; }
                    .mono { font-family: Consolas, monospace; font-size: 11px; word-break: break-all; }
                </style></head><body>
                """);
            sb.AppendLine("<h1>Duplicate File Report</h1>");
            sb.AppendLine($"<div class=\"subtitle\">{WebUtility.HtmlEncode(scopeDescription)} &bull; Groups: {groups:N0} &bull; Files: {rows.Count:N0} &bull; Reclaimable: {FormattingHelper.FormatFileSize(totalReclaimable)} &bull; Generated {DateTime.Now:yyyy-MM-dd HH:mm:ss}</div>");
            sb.AppendLine("<table><thead><tr>");
            foreach (string h in DuplicateHeaders)
            {
                sb.AppendLine($"<th>{WebUtility.HtmlEncode(h)}</th>");
            }
            sb.AppendLine("</tr></thead><tbody>");

            foreach (var r in rows)
            {
                string rowClass = r.GroupNumber % 2 == 0 ? " class=\"alt\"" : string.Empty;
                sb.AppendLine($"<tr{rowClass}>");
                sb.AppendLine($"<td>{r.GroupNumber}</td>");
                sb.AppendLine($"<td>{r.FileCountInGroup}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.FileName)}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.FileExtension)}</td>");
                sb.AppendLine($"<td>{(r.FileSize.HasValue ? r.FileSize.Value.ToString("N0") : string.Empty)}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.FileSizeDisplay)}</td>");
                sb.AppendLine($"<td>{r.ReclaimableBytes:N0}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.ReclaimableDisplay)}</td>");
                sb.AppendLine($"<td>{r.LastModifiedOn?.ToString("yyyy-MM-dd HH:mm:ss")}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.MachineName)}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.IpAddress)}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.MACAddress)}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.DirectoryPath)}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.FileRelativePath)}</td>");
                sb.AppendLine($"<td class=\"mono\">{WebUtility.HtmlEncode(r.Hash)}</td>");
                sb.AppendLine($"<td>{WebUtility.HtmlEncode(r.FileAbsolutePath)}</td>");
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</tbody></table></body></html>");
            File.WriteAllText(outputPath, sb.ToString(), new UTF8Encoding(false));
        }

        private static void WriteXlsx(
            string outputPath,
            string sheetName,
            string[] headers,
            double[] columnWidths,
            List<object?[]> rows,
            List<int> rowStyles)
        {
            string safeSheetName = XmlEscape(sheetName.Length > 31 ? sheetName[..31] : sheetName);

            using var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
            using var archive = new ZipArchive(fileStream, ZipArchiveMode.Create);

            WriteZipEntry(archive, "[Content_Types].xml", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
                  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
                  <Default Extension="xml" ContentType="application/xml"/>
                  <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
                  <Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>
                  <Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/>
                </Types>
                """);

            WriteZipEntry(archive, "_rels/.rels", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
                </Relationships>
                """);

            WriteZipEntry(archive, "xl/workbook.xml", $"""
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"
                          xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">
                  <sheets>
                    <sheet name="{safeSheetName}" sheetId="1" r:id="rId1"/>
                  </sheets>
                </workbook>
                """);

            WriteZipEntry(archive, "xl/_rels/workbook.xml.rels", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/>
                  <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>
                </Relationships>
                """);

            // Styles: 0=default, 1=header, 2=match(green), 3=mismatch(red), 4=renamed(amber), 5=new/alt(blue), 6=deleted(gray)
            WriteZipEntry(archive, "xl/styles.xml", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <styleSheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">
                  <fonts count="2">
                    <font><sz val="10"/><name val="Segoe UI"/></font>
                    <font><b/><sz val="10"/><color rgb="FFFFFFFF"/><name val="Segoe UI"/></font>
                  </fonts>
                  <fills count="9">
                    <fill><patternFill patternType="none"/></fill>
                    <fill><patternFill patternType="gray125"/></fill>
                    <fill><patternFill patternType="solid"><fgColor rgb="FF263238"/></patternFill></fill>
                    <fill><patternFill patternType="solid"><fgColor rgb="FFE8F5E9"/></patternFill></fill>
                    <fill><patternFill patternType="solid"><fgColor rgb="FFFFEBEE"/></patternFill></fill>
                    <fill><patternFill patternType="solid"><fgColor rgb="FFFFF8E1"/></patternFill></fill>
                    <fill><patternFill patternType="solid"><fgColor rgb="FFE3F2FD"/></patternFill></fill>
                    <fill><patternFill patternType="solid"><fgColor rgb="FFF0F0F0"/></patternFill></fill>
                    <fill><patternFill patternType="solid"><fgColor rgb="FFF3E5F5"/></patternFill></fill>
                  </fills>
                  <borders count="2">
                    <border><left/><right/><top/><bottom/><diagonal/></border>
                    <border>
                      <left style="thin"><color rgb="FFD0D0D0"/></left>
                      <right style="thin"><color rgb="FFD0D0D0"/></right>
                      <top style="thin"><color rgb="FFD0D0D0"/></top>
                      <bottom style="thin"><color rgb="FFD0D0D0"/></bottom>
                      <diagonal/>
                    </border>
                  </borders>
                  <cellXfs count="8">
                    <xf numFmtId="0" fontId="0" fillId="0" borderId="1" applyBorder="1"/>
                    <xf numFmtId="0" fontId="1" fillId="2" borderId="1" applyFont="1" applyFill="1" applyBorder="1"/>
                    <xf numFmtId="0" fontId="0" fillId="3" borderId="1" applyFill="1" applyBorder="1"/>
                    <xf numFmtId="0" fontId="0" fillId="4" borderId="1" applyFill="1" applyBorder="1"/>
                    <xf numFmtId="0" fontId="0" fillId="5" borderId="1" applyFill="1" applyBorder="1"/>
                    <xf numFmtId="0" fontId="0" fillId="6" borderId="1" applyFill="1" applyBorder="1"/>
                    <xf numFmtId="0" fontId="0" fillId="7" borderId="1" applyFill="1" applyBorder="1"/>
                    <xf numFmtId="0" fontId="0" fillId="8" borderId="1" applyFill="1" applyBorder="1"/>
                  </cellXfs>
                </styleSheet>
                """);

            string lastCol = GetExcelColumnName(headers.Length);
            int lastRow = rows.Count + 1;

            var ws = new StringBuilder(capacity: Math.Max(4096, rows.Count * 256));
            ws.AppendLine("""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>""");
            ws.AppendLine("""<worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">""");
            ws.AppendLine("""  <sheetViews><sheetView workbookViewId="0"><pane ySplit="1" topLeftCell="A2" activePane="bottomLeft" state="frozen"/></sheetView></sheetViews>""");
            ws.AppendLine("  <cols>");
            for (int c = 0; c < headers.Length; c++)
            {
                double width = c < columnWidths.Length ? columnWidths[c] : 18;
                ws.AppendLine($"    <col min=\"{c + 1}\" max=\"{c + 1}\" width=\"{width.ToString(CultureInfo.InvariantCulture)}\" customWidth=\"1\"/>");
            }
            ws.AppendLine("  </cols>");
            ws.AppendLine("  <sheetData>");

            // Header row
            ws.AppendLine("    <row r=\"1\">");
            for (int c = 0; c < headers.Length; c++)
            {
                string cellRef = $"{GetExcelColumnName(c + 1)}1";
                ws.Append($"      <c r=\"{cellRef}\" s=\"1\" t=\"inlineStr\"><is><t>{XmlEscape(headers[c])}</t></is></c>");
            }
            ws.AppendLine("\n    </row>");

            // Data rows
            for (int r = 0; r < rows.Count; r++)
            {
                int excelRow = r + 2;
                int style = r < rowStyles.Count ? rowStyles[r] : 0;
                ws.AppendLine($"    <row r=\"{excelRow}\">");

                object?[] rowValues = rows[r];
                for (int c = 0; c < headers.Length; c++)
                {
                    string cellRef = $"{GetExcelColumnName(c + 1)}{excelRow}";
                    object? val = c < rowValues.Length ? rowValues[c] : null;

                    if (val is int intVal)
                    {
                        ws.Append($"      <c r=\"{cellRef}\" s=\"{style}\"><v>{intVal}</v></c>");
                    }
                    else if (val is long longVal)
                    {
                        ws.Append($"      <c r=\"{cellRef}\" s=\"{style}\"><v>{longVal}</v></c>");
                    }
                    else
                    {
                        string text = val?.ToString() ?? string.Empty;
                        ws.Append($"      <c r=\"{cellRef}\" s=\"{style}\" t=\"inlineStr\"><is><t xml:space=\"preserve\">{XmlEscape(text)}</t></is></c>");
                    }
                }

                ws.AppendLine("\n    </row>");
            }

            ws.AppendLine("  </sheetData>");
            ws.AppendLine($"  <autoFilter ref=\"A1:{lastCol}{lastRow}\"/>");
            ws.AppendLine("</worksheet>");

            WriteZipEntry(archive, "xl/worksheets/sheet1.xml", ws.ToString());
        }

        private static void WriteZipEntry(ZipArchive archive, string entryPath, string content)
        {
            var entry = archive.CreateEntry(entryPath, CompressionLevel.Fastest);
            using var stream = entry.Open();
            using var writer = new StreamWriter(stream, new UTF8Encoding(false));
            writer.Write(content);
        }

        private static string GetExcelColumnName(int oneBasedColumn)
        {
            int dividend = oneBasedColumn;
            string name = string.Empty;
            while (dividend > 0)
            {
                int modulo = (dividend - 1) % 26;
                name = Convert.ToChar('A' + modulo) + name;
                dividend = (dividend - modulo) / 26;
            }
            return name;
        }

        private static string XmlEscape(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            var sb = new StringBuilder(value.Length);
            foreach (char ch in value)
            {
                // Strip invalid XML 1.0 control characters.
                if (ch < 0x20 && ch != '\t' && ch != '\n' && ch != '\r')
                {
                    continue;
                }
                sb.Append(ch switch
                {
                    '&' => "&amp;",
                    '<' => "&lt;",
                    '>' => "&gt;",
                    '"' => "&quot;",
                    '\'' => "&apos;",
                    _ => ch.ToString()
                });
            }
            return sb.ToString();
        }
    }
}
