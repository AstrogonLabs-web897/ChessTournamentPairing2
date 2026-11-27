using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;

namespace ChessTournamentPairing2
{
    public class GoogleSheetsService
    {
        private readonly string _spreadsheetId;
        private readonly string _credentialPath;

        public GoogleSheetsService(string spreadsheetId, string credentialPath = "credentials.json")
        {
            _spreadsheetId = spreadsheetId;
            _credentialPath = credentialPath;
        }

        private SheetsService CreateService(string scope)
        {
            GoogleCredential credential;
            using (var stream = new FileStream(_credentialPath, FileMode.Open, FileAccess.Read))
            {
                credential = CredentialFactory.FromStream<ServiceAccountCredential>(stream)
                    .ToGoogleCredential()
                    .CreateScoped(scope);
            }

            return new SheetsService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = "Chess Tournament Linker"
            });
        }

        public List<string> GetSheetNames()
        {
            var service = CreateService(SheetsService.Scope.SpreadsheetsReadonly);
            var spreadsheet = service.Spreadsheets.Get(_spreadsheetId).Execute();

            var titles = new List<string>();
            foreach (var sheet in spreadsheet.Sheets)
            {
                titles.Add(sheet.Properties.Title);
            }
            return titles;
        }

        public List<Player> LoadPlayers(string sheetName)
        {
            var service = CreateService(SheetsService.Scope.SpreadsheetsReadonly);
            string range = $"{sheetName}!A1:D200";
            var values = service.Spreadsheets.Values.Get(_spreadsheetId, range).Execute().Values;

            var players = new List<Player>();
            if (values == null) return players;

            foreach (var row in values)
            {
                if (row.Count >= 3)
                {
                    string idStr = row[0]?.ToString() ?? "";
                    string nameStr = row[1]?.ToString() ?? "Без имени";
                    string ratingStr = row[2]?.ToString() ?? "0";

                    if (int.TryParse(idStr, out int parsedId) &&
                        double.TryParse(ratingStr.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out double parsedRating))
                    {
                        players.Add(new Player
                        {
                            Id = parsedId,
                            Name = nameStr,
                            Rating = parsedRating
                        });
                    }
                }
            }
            return players;
        }

        public (string SheetTitle, int BoardsCount) UploadPairings(string baseSheetName, int round, IEnumerable<string> pairingLines)
        {
            var service = CreateService(SheetsService.Scope.Spreadsheets);
            string newSheetTitle = $"Пары_{baseSheetName}_Тур{round}_{DateTime.Now:HHmm}";

            var addSheetRequest = new AddSheetRequest { Properties = new SheetProperties { Title = newSheetTitle } };
            var batchUpdate = new BatchUpdateSpreadsheetRequest
            {
                Requests = new List<Request> { new Request { AddSheet = addSheetRequest } }
            };
            service.Spreadsheets.BatchUpdate(batchUpdate, _spreadsheetId).Execute();

            IList<IList<object>> rowsToWrite = new List<IList<object>>
            {
                new List<object> { "№ Доски / Статус", "Состав пары (Белые vs Черные)", "Результат партии" }
            };

            int boardNum = 1;
            foreach (string lineText in pairingLines)
            {
                string boardLabel = lineText.Contains("BYE") || lineText.Contains("ВЫХОДНОЙ") ? "BYE" : $"Доска {boardNum++}";
                rowsToWrite.Add(new List<object> { boardLabel, lineText, "" });
            }

            var valueRange = new ValueRange { Values = rowsToWrite };
            var updateRequest = service.Spreadsheets.Values.Update(valueRange, _spreadsheetId, $"{newSheetTitle}!A1");
            updateRequest.ValueInputOption = SpreadsheetsResource.ValuesResource.UpdateRequest.ValueInputOptionEnum.USERENTERED;
            updateRequest.Execute();

            return (newSheetTitle, boardNum - 1);
        }
    }
}

