using System;
using System.Collections.Generic;
using System.Globalization;

namespace TheFirstKing.Editor.Content
{
    /// <summary>
    /// One line of a <see cref="CsvTable"/>, read by column name.
    /// </summary>
    /// <remarks>
    /// Immutable. A cell missing at the end of the line reads as empty. Every reading error is a
    /// <see cref="FormatException"/> with the table, the line and the column, ready to be shown as is.
    /// </remarks>
    public sealed class CsvRow
    {
        private readonly string _tableName;
        private readonly string[] _cells;
        private readonly IReadOnlyDictionary<string, int> _columnIndexes;

        internal CsvRow(string tableName, int line, string[] cells, IReadOnlyDictionary<string, int> columnIndexes)
        {
            _tableName = tableName;
            Line = line;
            _cells = cells;
            _columnIndexes = columnIndexes;
        }

        /// <summary>The line number in the file, counted from 1 (comments and empty lines included).</summary>
        public int Line { get; }

        /// <summary>
        /// The text of a cell, trimmed. Empty when the cell is empty or missing at the end of the line.
        /// </summary>
        /// <exception cref="FormatException">Thrown when the table has no such column.</exception>
        public string GetText(string column)
        {
            if (column == null)
            {
                throw new ArgumentNullException(nameof(column));
            }

            if (!_columnIndexes.TryGetValue(column, out int index))
            {
                throw new FormatException($"{_tableName}: the header has no column {column}.");
            }

            return index < _cells.Length ? _cells[index] : string.Empty;
        }

        /// <summary>
        /// A cell that must hold a whole number.
        /// </summary>
        /// <exception cref="FormatException">Thrown when the cell is empty or is not a whole number.</exception>
        public int GetInt(string column)
        {
            string text = GetText(column);
            if (text.Length == 0)
            {
                throw Error(column, "the cell is empty; write a whole number.");
            }

            return ParseInt(column, text);
        }

        /// <summary>
        /// A cell that may be left empty.
        /// </summary>
        /// <param name="column">The column.</param>
        /// <param name="whenEmpty">The value of an empty cell (the "none" of that column).</param>
        /// <exception cref="FormatException">Thrown when the cell is not empty and is not a whole number.</exception>
        public int GetIntOrDefault(string column, int whenEmpty)
        {
            string text = GetText(column);
            return text.Length == 0 ? whenEmpty : ParseInt(column, text);
        }

        /// <summary>
        /// A cell that must be 0 (no) or 1 (yes). Numbers survive Excel; "true"/"false" would be translated.
        /// </summary>
        /// <exception cref="FormatException">Thrown when the cell is anything else.</exception>
        public bool GetFlag(string column)
        {
            int value = GetInt(column);
            if (value != 0 && value != 1)
            {
                throw Error(column, $"'{value}' is not 0 (no) or 1 (yes).");
            }

            return value == 1;
        }

        /// <summary>
        /// A cell that must hold the name of a value of an enum, as the Inspector shows it (e.g. "LightInfantry").
        /// </summary>
        /// <exception cref="FormatException">Thrown when the cell is empty, a number or not one of the names.</exception>
        public TEnum GetEnum<TEnum>(string column)
            where TEnum : struct, Enum
        {
            string text = GetText(column);

            // Enum.TryParse also accepts numbers ("7"), which would hide a typo: only names are valid.
            bool isName = text.Length > 0 && !char.IsDigit(text[0]) && text[0] != '-';
            if (isName && Enum.TryParse(text, false, out TEnum value) && Enum.IsDefined(typeof(TEnum), value))
            {
                return value;
            }

            throw Error(column, $"'{text}' is not one of {string.Join(", ", Enum.GetNames(typeof(TEnum)))}.");
        }

        /// <summary>
        /// An error about one cell of this row, with the table, the line and the column.
        /// </summary>
        public FormatException Error(string column, string message)
        {
            return new FormatException($"{_tableName}, line {Line}, column {column}: {message}");
        }

        /// <summary>
        /// An error about this whole row, with the table and the line.
        /// </summary>
        public FormatException Error(string message)
        {
            return new FormatException($"{_tableName}, line {Line}: {message}");
        }

        private int ParseInt(string column, string text)
        {
            if (!int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value))
            {
                throw Error(column, $"'{text}' is not a whole number.");
            }

            return value;
        }
    }
}
