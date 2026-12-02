using System;
using System.Collections.Generic;

namespace TheFirstKing.Editor.Content
{
    /// <summary>
    /// A content table read from a text file: one header line with the column names, then one line per row,
    /// cells separated by <see cref="Separator"/> (what Excel uses for CSV with Portuguese settings).
    /// </summary>
    /// <remarks>
    /// Immutable. Empty lines and lines starting with <see cref="CommentMark"/> are skipped, so a table can explain
    /// itself. Cells are trimmed; quoted cells are not supported (no cell of these tables needs a separator inside).
    /// Every problem is a <see cref="FormatException"/> that names the table and the line, because the person who
    /// fixes it is looking at the file, not at the code.
    /// </remarks>
    public sealed class CsvTable
    {
        /// <summary>The character between two cells.</summary>
        public const char Separator = ';';

        /// <summary>A line that starts with this character is a comment.</summary>
        public const char CommentMark = '#';

        private const char ByteOrderMark = '﻿';
        private const char Quote = '"';

        private readonly Dictionary<string, int> _columnIndexes;

        private CsvTable(string name, IReadOnlyList<string> columns, Dictionary<string, int> columnIndexes, IReadOnlyList<CsvRow> rows)
        {
            Name = name;
            Columns = columns;
            _columnIndexes = columnIndexes;
            Rows = rows;
        }

        /// <summary>The name of the table, used in error messages (the file name).</summary>
        public string Name { get; }

        /// <summary>The column names, in the order of the header line.</summary>
        public IReadOnlyList<string> Columns { get; }

        /// <summary>The rows, in the order of the file.</summary>
        public IReadOnlyList<CsvRow> Rows { get; }

        /// <summary>
        /// Reads a table from the text of a file.
        /// </summary>
        /// <param name="name">The name of the table, for error messages (e.g. "Units.csv").</param>
        /// <param name="text">The whole text of the file.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="name"/> or <paramref name="text"/> is null.</exception>
        /// <exception cref="FormatException">
        /// Thrown when there is no header line, a column name is empty or repeated, a line has more cells than the header
        /// or a cell has a quote.
        /// </exception>
        public static CsvTable Parse(string name, string text)
        {
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name));
            }

            if (text == null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            string[] lines = text.TrimStart(ByteOrderMark).Split('\n');
            List<string> columns = null;
            var columnIndexes = new Dictionary<string, int>(StringComparer.Ordinal);
            var rows = new List<CsvRow>();
            for (int i = 0; i < lines.Length; i++)
            {
                int lineNumber = i + 1;
                string line = lines[i].TrimEnd('\r');
                if (IsSkipped(line))
                {
                    continue;
                }

                string[] cells = SplitCells(name, lineNumber, line);
                if (columns == null)
                {
                    columns = ReadHeader(name, lineNumber, cells, columnIndexes);
                    continue;
                }

                if (cells.Length > columns.Count)
                {
                    throw new FormatException(
                        $"{name}, line {lineNumber}: {cells.Length} cells, but the header has only {columns.Count} columns.");
                }

                rows.Add(new CsvRow(name, lineNumber, cells, columnIndexes));
            }

            if (columns == null)
            {
                throw new FormatException($"{name}: no header line (the first line that is not empty nor a comment).");
            }

            return new CsvTable(name, columns.AsReadOnly(), columnIndexes, rows.AsReadOnly());
        }

        /// <summary>
        /// Returns <c>true</c> when the header has a column with this name (exact spelling).
        /// </summary>
        public bool HasColumn(string column)
        {
            return column != null && _columnIndexes.ContainsKey(column);
        }

        /// <summary>
        /// Checks that the header has every one of these columns.
        /// </summary>
        /// <exception cref="FormatException">Thrown when one is missing, naming all the missing ones.</exception>
        public void RequireColumns(IEnumerable<string> columns)
        {
            if (columns == null)
            {
                throw new ArgumentNullException(nameof(columns));
            }

            var missing = new List<string>();
            foreach (string column in columns)
            {
                if (!HasColumn(column))
                {
                    missing.Add(column);
                }
            }

            if (missing.Count > 0)
            {
                throw new FormatException($"{Name}: the header has no column {string.Join(", ", missing)}.");
            }
        }

        private static bool IsSkipped(string line)
        {
            string trimmed = line.Trim();
            if (trimmed.Length == 0 || trimmed[0] == CommentMark)
            {
                return true;
            }

            // A line of separators only is what Excel saves for an empty row.
            return trimmed.Trim(Separator).Trim().Length == 0;
        }

        private static string[] SplitCells(string name, int lineNumber, string line)
        {
            if (line.IndexOf(Quote) >= 0)
            {
                throw new FormatException($"{name}, line {lineNumber}: quotes are not supported; remove them.");
            }

            string[] cells = line.Split(Separator);
            for (int i = 0; i < cells.Length; i++)
            {
                cells[i] = cells[i].Trim();
            }

            // Excel may end a line with separators of empty cells; they add nothing.
            int count = cells.Length;
            while (count > 0 && cells[count - 1].Length == 0)
            {
                count--;
            }

            if (count == cells.Length)
            {
                return cells;
            }

            var trimmed = new string[count];
            Array.Copy(cells, trimmed, count);
            return trimmed;
        }

        private static List<string> ReadHeader(string name, int lineNumber, string[] cells, Dictionary<string, int> columnIndexes)
        {
            var columns = new List<string>(cells.Length);
            for (int i = 0; i < cells.Length; i++)
            {
                if (cells[i].Length == 0)
                {
                    throw new FormatException($"{name}, line {lineNumber}: column {i + 1} of the header has no name.");
                }

                if (columnIndexes.ContainsKey(cells[i]))
                {
                    throw new FormatException($"{name}, line {lineNumber}: the column '{cells[i]}' appears twice in the header.");
                }

                columnIndexes.Add(cells[i], i);
                columns.Add(cells[i]);
            }

            return columns;
        }
    }
}
