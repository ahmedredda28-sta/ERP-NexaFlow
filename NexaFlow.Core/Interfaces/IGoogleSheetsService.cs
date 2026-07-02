namespace NexaFlow.Core.Interfaces
{
    public interface IGoogleSheetsService
    {
        Task<bool> AppendRowsAsync(
            string spreadsheetId,
            string sheetName,
            IEnumerable<IList<object>> rows,
            CancellationToken ct = default);
    }
}
