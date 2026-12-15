using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using Ionic.Zip;

/// <summary>
/// Generates standards-compliant .xlsx workbooks using Ionic.Zip (already in Bin)
/// without external Excel/EPPlus dependencies, ensuring compatibility on mobile and desktop.
/// </summary>
public static class ExcelExportHelper
{
    public static void ExportDataTableToXlsx(HttpResponse response, DataTable dt, string sheetName, string fileName)
    {
        if (response == null) throw new ArgumentNullException("response");
        if (dt == null) throw new ArgumentNullException("dt");

        byte[] fileBytes = BuildXlsxBytes(dt, string.IsNullOrEmpty(sheetName) ? "Sheet1" : sheetName);

        response.Clear();
        response.ClearHeaders();
        response.ClearContent();
        response.Buffer = true;
        response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        response.AddHeader("Content-Disposition", "attachment; filename=\"" + SanitizeFileName(fileName) + "\"");
        response.AddHeader("Content-Length", fileBytes.Length.ToString());
        response.BinaryWrite(fileBytes);
        response.Flush();
        response.SuppressContent = true;

        if (HttpContext.Current != null && HttpContext.Current.ApplicationInstance != null)
        {
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
    }

    public static byte[] BuildXlsxBytes(DataTable dt, string sheetName)
    {
        string safeSheetName = SanitizeSheetName(sheetName);

        using (MemoryStream ms = new MemoryStream())
        {
            using (ZipFile zip = new ZipFile())
            {
                zip.AlternateEncodingUsage = ZipOption.Always;
                zip.AlternateEncoding = Encoding.UTF8;

                zip.AddEntry("[Content_Types].xml", BuildContentTypesXml(), Encoding.UTF8);
                zip.AddEntry("_rels/.rels", BuildRootRelsXml(), Encoding.UTF8);
                zip.AddEntry("xl/workbook.xml", BuildWorkbookXml(safeSheetName), Encoding.UTF8);
                zip.AddEntry("xl/_rels/workbook.xml.rels", BuildWorkbookRelsXml(), Encoding.UTF8);
                zip.AddEntry("xl/styles.xml", BuildStylesXml(), Encoding.UTF8);
                zip.AddEntry("xl/worksheets/sheet1.xml", BuildWorksheetXml(dt), Encoding.UTF8);

                zip.Save(ms);
            }

            return ms.ToArray();
        }
    }

    private static string BuildContentTypesXml()
    {
        return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
            + "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">"
            + "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>"
            + "<Default Extension=\"xml\" ContentType=\"application/xml\"/>"
            + "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>"
            + "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>"
            + "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>"
            + "</Types>";
    }

    private static string BuildRootRelsXml()
    {
        return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
            + "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">"
            + "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>"
            + "</Relationships>";
    }

    private static string BuildWorkbookXml(string sheetName)
    {
        return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
            + "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" "
            + "xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">"
            + "<sheets><sheet name=\"" + EscapeXml(sheetName) + "\" sheetId=\"1\" r:id=\"rId1\"/></sheets>"
            + "</workbook>";
    }

    private static string BuildWorkbookRelsXml()
    {
        return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
            + "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">"
            + "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>"
            + "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>"
            + "</Relationships>";
    }

    private static string BuildStylesXml()
    {
        return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
            + "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">"
            + "<fonts count=\"2\">"
            + "<font><sz val=\"11\"/><name val=\"Calibri\"/></font>"
            + "<font><b/><sz val=\"11\"/><name val=\"Calibri\"/></font>"
            + "</fonts>"
            + "<fills count=\"3\">"
            + "<fill><patternFill patternType=\"none\"/></fill>"
            + "<fill><patternFill patternType=\"gray125\"/></fill>"
            + "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFD3D3D3\"/><bgColor indexed=\"64\"/></patternFill></fill>"
            + "</fills>"
            + "<borders count=\"1\"><border><left/><right/><top/><bottom/><diagonal/></border></borders>"
            + "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>"
            + "<cellXfs count=\"2\">"
            + "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>"
            + "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"2\" borderId=\"0\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyAlignment=\"1\">"
            + "<alignment horizontal=\"center\" vertical=\"center\"/>"
            + "</xf>"
            + "</cellXfs>"
            + "</styleSheet>";
    }

    private static string BuildWorksheetXml(DataTable dt)
    {
        int colCount = dt.Columns.Count;
        int[] maxWidths = new int[colCount];

        for (int c = 0; c < colCount; c++)
        {
            string header = dt.Columns[c].ColumnName ?? string.Empty;
            maxWidths[c] = Math.Max(10, header.Length + 4);
        }

        foreach (DataRow row in dt.Rows)
        {
            for (int c = 0; c < colCount; c++)
            {
                object val = row[c];
                if (val != null && val != DBNull.Value)
                {
                    int len = val.ToString().Trim().Length + 2;
                    if (len > maxWidths[c]) maxWidths[c] = len;
                }
            }
        }

        StringBuilder sb = new StringBuilder();
        sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
        sb.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");

        if (colCount > 0)
        {
            sb.Append("<cols>");
            for (int c = 0; c < colCount; c++)
            {
                double width = Math.Min(60, Math.Max(10, maxWidths[c]));
                sb.AppendFormat("<col min=\"{0}\" max=\"{0}\" width=\"{1}\" customWidth=\"1\"/>", c + 1, width);
            }
            sb.Append("</cols>");
        }

        sb.Append("<sheetData>");

        // Header row (style s="1": bold, centered, LightGray fill)
        sb.Append("<row r=\"1\">");
        for (int c = 0; c < colCount; c++)
        {
            string cellRef = GetColumnLetter(c) + "1";
            string headerText = EscapeXml(dt.Columns[c].ColumnName ?? string.Empty);
            sb.AppendFormat("<c r=\"{0}\" s=\"1\" t=\"inlineStr\"><is><t xml:space=\"preserve\">{1}</t></is></c>", cellRef, headerText);
        }
        sb.Append("</row>");

        // Data rows: write values as inlineStr to prevent 10+ digit IDs/phone numbers turning into scientific notation
        for (int r = 0; r < dt.Rows.Count; r++)
        {
            int excelRow = r + 2;
            sb.AppendFormat("<row r=\"{0}\">", excelRow);
            DataRow row = dt.Rows[r];
            for (int c = 0; c < colCount; c++)
            {
                string cellRef = GetColumnLetter(c) + excelRow.ToString();
                object val = row[c];
                string text = (val == null || val == DBNull.Value) ? string.Empty : val.ToString();
                sb.AppendFormat("<c r=\"{0}\" t=\"inlineStr\"><is><t xml:space=\"preserve\">{1}</t></is></c>", cellRef, EscapeXml(text));
            }
            sb.Append("</row>");
        }

        sb.Append("</sheetData></worksheet>");
        return sb.ToString();
    }

    private static string GetColumnLetter(int zeroBasedIndex)
    {
        int dividend = zeroBasedIndex + 1;
        string columnName = string.Empty;
        while (dividend > 0)
        {
            int modulo = (dividend - 1) % 26;
            columnName = Convert.ToChar(65 + modulo) + columnName;
            dividend = (dividend - modulo) / 26;
        }
        return columnName;
    }

    private static string EscapeXml(string input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;

        StringBuilder sb = new StringBuilder(input.Length);
        for (int i = 0; i < input.Length; i++)
        {
            char ch = input[i];
            // Strip invalid XML 1.0 control characters
            if (ch < 0x20 && ch != '\t' && ch != '\n' && ch != '\r')
            {
                continue;
            }
            switch (ch)
            {
                case '&': sb.Append("&amp;"); break;
                case '<': sb.Append("&lt;"); break;
                case '>': sb.Append("&gt;"); break;
                case '"': sb.Append("&quot;"); break;
                case '\'': sb.Append("&apos;"); break;
                default: sb.Append(ch); break;
            }
        }
        return sb.ToString();
    }

    private static string SanitizeSheetName(string name)
    {
        if (string.IsNullOrEmpty(name)) return "Sheet1";
        char[] invalid = new char[] { '\\', '/', '?', '*', '[', ']', ':' };
        string cleaned = name;
        for (int i = 0; i < invalid.Length; i++)
        {
            cleaned = cleaned.Replace(invalid[i], '_');
        }
        cleaned = cleaned.Trim();
        if (cleaned.Length > 31) cleaned = cleaned.Substring(0, 31);
        return string.IsNullOrEmpty(cleaned) ? "Sheet1" : cleaned;
    }

    private static string SanitizeFileName(string fileName)
    {
        if (string.IsNullOrEmpty(fileName)) return "Export.xlsx";
        return fileName.Replace("\"", string.Empty).Replace("\r", string.Empty).Replace("\n", string.Empty);
    }
}
