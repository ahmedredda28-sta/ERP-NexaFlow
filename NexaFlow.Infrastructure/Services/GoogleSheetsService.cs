using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NexaFlow.Core.Interfaces;

namespace NexaFlow.Infrastructure.Services
{
    public class GoogleSheetsService : IGoogleSheetsService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<GoogleSheetsService> _logger;

        public GoogleSheetsService(IConfiguration config, ILogger<GoogleSheetsService> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task<bool> AppendRowsAsync(string spreadsheetId, string sheetName, IEnumerable<IList<object>> rows, CancellationToken ct = default)
        {
            var serviceAccountJson = _config["Integrations:GoogleSheets:ServiceAccountJson"];
            if (string.IsNullOrWhiteSpace(serviceAccountJson))
            {
                _logger.LogWarning("Google Sheets not configured - skipping export");
                return false;
            }

            var credential = GoogleCredential.FromJson(serviceAccountJson).CreateScoped(SheetsService.Scope.Spreadsheets);
            var service = new SheetsService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = "NexaFlow"
            });

            var valueRange = new ValueRange
            {
                Values = rows.ToList()
            };

            var range = $"{sheetName}!A1";
            var request = service.Spreadsheets.Values.Append(valueRange, spreadsheetId, range);
            request.ValueInputOption = SpreadsheetsResource.ValuesResource.AppendRequest.ValueInputOptionEnum.USERENTERED;

            await request.ExecuteAsync(ct);
            return true;
        }
    }
}
