using System;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ArendaApp.Services
{
    /// <summary>
    /// Работа с ТестКейс.docx через OpenXml:
    /// заполнение столбцов «Действие», «Ожидаемый результат», «Результат».
    /// </summary>
    public class TestCaseDocService
    {
        private readonly string _path;

        public TestCaseDocService(string path) => _path = path;

        public bool FileExists => File.Exists(_path);

        /// <summary>
        /// Записать строку rowIndex (0-based от первой строки данных).
        /// Пустая строка = не перезаписывать ячейку.
        /// </summary>
        public void WriteRow(int rowIndex, string action, string expected, string actual)
        {
            if (!FileExists) return;

            using var doc = WordprocessingDocument.Open(_path, isEditable: true);
            var body = doc.MainDocumentPart!.Document.Body!;
            var table = body.Descendants<Table>().FirstOrDefault()
                        ?? throw new Exception("Таблица не найдена в документе");

            var rows = table.Descendants<TableRow>().ToList();
            // строки 0 и 1 — заголовки, данные начинаются с индекса 2
            int targetIdx = rowIndex + 2;

            while (rows.Count <= targetIdx)
            {
                var newRow = (TableRow)rows[2].CloneNode(deep: true);
                foreach (var cell in newRow.Descendants<TableCell>())
                    ClearCell(cell);
                table.AppendChild(newRow);
                rows = table.Descendants<TableRow>().ToList();
            }

            var dataRow = rows[targetIdx];
            var cells = dataRow.Descendants<TableCell>().ToList();

            if (cells.Count >= 1 && !string.IsNullOrEmpty(action))   SetCell(cells[0], action);
            if (cells.Count >= 2 && !string.IsNullOrEmpty(expected)) SetCell(cells[1], expected);
            if (cells.Count >= 3 && !string.IsNullOrEmpty(actual))   SetCell(cells[2], actual);

            doc.Save();
        }

        private static void ClearCell(TableCell cell)
        {
            foreach (var para in cell.Descendants<Paragraph>())
                foreach (var run in para.Descendants<Run>().ToList())
                    run.Remove();
        }

        private static void SetCell(TableCell cell, string text)
        {
            var para = cell.Descendants<Paragraph>().FirstOrDefault();
            if (para == null) { para = new Paragraph(); cell.AppendChild(para); }
            foreach (var run in para.Descendants<Run>().ToList()) run.Remove();
            para.AppendChild(new Run(
                new Text(text) { Space = SpaceProcessingModeValues.Preserve }));
        }
    }
}
