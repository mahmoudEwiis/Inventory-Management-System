using System.Text;

namespace InventoryManagement.Web.Exports;

/// <summary>Builds a CSV file (RFC 4180) that Excel opens correctly, Arabic included.</summary>
public static class CsvFile
{
    // A byte order mark tells Excel the file is UTF-8; without it Arabic shows as garbage.
    private static readonly UTF8Encoding Utf8WithBom = new(encoderShouldEmitUTF8Identifier: true);

    /// <param name="header">Column titles.</param>
    /// <param name="rows">One array per line. Cells marked as text get the formula guard (see <see cref="Text"/>).</param>
    public static byte[] Build(IEnumerable<string> header, IEnumerable<IEnumerable<CsvCell>> rows)
    {
        var csv = new StringBuilder();
        AppendLine(csv, header.Select(Text));
        foreach (var row in rows)
        {
            AppendLine(csv, row);
        }

        return Utf8WithBom.GetPreamble().Concat(Utf8WithBom.GetBytes(csv.ToString())).ToArray();
    }

    /// <summary>
    /// A text cell typed by a user (a product name, say). One that starts with
    /// = + - @ or a tab would run as a formula in Excel, so it gets a leading '.
    /// </summary>
    public static CsvCell Text(string? value)
    {
        var text = value ?? "";
        return new CsvCell(text.Length > 0 && "=+-@\t\r".Contains(text[0]) ? "'" + text : text);
    }

    /// <summary>A number or other value the app wrote itself; written as it is.</summary>
    public static CsvCell Value(string value) => new(value);

    private static void AppendLine(StringBuilder csv, IEnumerable<CsvCell> cells)
    {
        csv.AppendJoin(',', cells.Select(c => Quote(c.Value)));
        csv.Append("\r\n");
    }

    // Quotes only when needed: a comma, a quote or a line break. Quotes inside are doubled.
    private static string Quote(string value) =>
        value.IndexOfAny([',', '"', '\r', '\n']) >= 0
            ? "\"" + value.Replace("\"", "\"\"") + "\""
            : value;
}

/// <summary>One cell, already guarded; make it with CsvFile.Text or CsvFile.Value.</summary>
public readonly record struct CsvCell(string Value);
