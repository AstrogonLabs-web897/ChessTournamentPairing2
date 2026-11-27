using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;

namespace ChessTournamentPairing2
{
    public class FileManagerService
    {
            public string GetTournamentsDirectory()
            {
                string docsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string tournamentsFolder = Path.Combine(docsPath, "ChessTournaments");
                if (!Directory.Exists(tournamentsFolder))
                    Directory.CreateDirectory(tournamentsFolder);
                return tournamentsFolder;
            }

            public void ExportPairings(string filePath, string sheetName, string systemName, int round, List<Matchup> pairings)
            {
                List<string> lines = new List<string>();
                bool isCsv = filePath.EndsWith(".csv", StringComparison.OrdinalIgnoreCase);

                if (isCsv)
                {
                    lines.Add($"Турнир: {sheetName};Система: {systemName};Тур: {round}");
                    lines.Add("Доска;Белые (ФИО);Очки (Б);Черные (ФИО);Очки (Ч);Результат");

                    int boardNumber = 1;
                    foreach (var match in pairings)
                    {
                        if (match.IsByeMatch)
                            lines.Add($"BYE;{match.White.Name};{match.White.Points};ВЫХОДНОЙ;-;1 - 0");
                        else
                            lines.Add($"{boardNumber++};{match.White.Name};{match.White.Points};{match.Black.Name};{match.Black.Points};");
                    }
                }
                else
                {
                    lines.Add("==================================================================");
                    lines.Add($"ТУРНИР: {sheetName} | ТУР №{round}");
                    lines.Add($"СИСТЕМА: {systemName}");
                    lines.Add("==================================================================");
                    lines.Add("");

                    int boardNumber = 1;
                    foreach (var match in pairings)
                    {
                        if (match.IsByeMatch)
                            lines.Add($"[ВЫХОДНОЙ] {match.White.Name} ({match.White.Points} очков) — получает +1 очко (BYE)");
                        else
                            lines.Add($"Доска №{boardNumber++,-2} | [Белые] {match.White.Name} ({match.White.Points})  VS  [Черные] {match.Black.Name} ({match.Black.Points})");
                    }
                    lines.Add("");
                    lines.Add("==================================================================");
                }

                File.WriteAllLines(filePath, lines, Encoding.UTF8);
            }

            public (List<string> Items, int BoardsCount) ImportPairings(string filePath)
            {
                string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
                var items = new List<string>();
                int boardsCount = 0;
                bool isCsv = filePath.EndsWith(".csv", StringComparison.OrdinalIgnoreCase);

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    if (isCsv)
                    {
                        if (line.StartsWith("Турнир:") || line.StartsWith("Доска;")) continue;
                        string[] parts = line.Split(';');
                        if (parts.Length >= 5)
                        {
                            if (parts[0] == "BYE")
                                items.Add($"[ВЫХОДНОЙ] {parts[1]} ({parts[2]}) — получает +1 очко (BYE)");
                            else
                            {
                                items.Add($"Доска №{parts[0]} | [Б] {parts[1]} ({parts[2]}) vs [Ч] {parts[3]} ({parts[4]})");
                                boardsCount++;
                            }
                        }
                    }
                    else if (line.StartsWith("Доска №") || line.StartsWith("[ВЫХОДНОЙ]"))
                    {
                        items.Add(line);
                        if (line.StartsWith("Доска №")) boardsCount++;
                    }
                }
                return (items, boardsCount);
            }

            public void RenderPrintPage(PrintPageEventArgs e, string sheetName, string systemName, int round, List<string> items, ref int printLineIndex)
            {
                if (e.Graphics == null) return;

                using Font titleFont = new Font("Segoe UI", 14, FontStyle.Bold);
                using Font subTitleFont = new Font("Segoe UI", 10, FontStyle.Italic);
                using Font bodyFont = new Font("Consolas", 11, FontStyle.Regular);

                float leftMargin = e.MarginBounds.Left;
                float yPos = e.MarginBounds.Top;

                if (printLineIndex == 0)
                {
                    e.Graphics.DrawString($"ШАХМАТНЫЙ ТУРНИР: {sheetName}", titleFont, Brushes.Black, leftMargin, yPos);
                    yPos += 30;
                    e.Graphics.DrawString($"Система: {systemName} | Тур №{round} | Дата: {DateTime.Now:dd.MM.yyyy}", subTitleFont, Brushes.DimGray, leftMargin, yPos);
                    yPos += 25;
                    e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, e.MarginBounds.Right, yPos);
                    yPos += 15;
                }

                float lineHeight = bodyFont.GetHeight(e.Graphics) + 8;

                while (printLineIndex < items.Count)
                {
                    if (yPos + lineHeight > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    e.Graphics.DrawString(items[printLineIndex], bodyFont, Brushes.Black, leftMargin, yPos);
                    yPos += lineHeight;
                    printLineIndex++;
                }

                e.HasMorePages = false;
                printLineIndex = 0;
            }
    }
}
