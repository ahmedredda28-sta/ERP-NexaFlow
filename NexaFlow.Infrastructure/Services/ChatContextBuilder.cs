using NexaFlow.Core.Entities;
using NexaFlow.Core.Interfaces;

namespace NexaFlow.Infrastructure.Services
{
    public class ChatContextBuilder
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentTenantService _tenant;

        public ChatContextBuilder(IUnitOfWork uow, ICurrentTenantService tenant)
        {
            _uow = uow;
            _tenant = tenant;
        }

        public async Task<string> BuildContextAsync(CancellationToken ct)
        {
            var products = await _uow.Products.GetAllAsync(ct);
            var attendance = await _uow.Attendance.GetAllAsync(ct);
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);

            var lowStockProducts = products.Count(p => p.IsLowStock);
            var totalProducts = products.Count();
            var presentToday = attendance.Count(a => a.Date == today && (a.Status == AttendanceStatus.Present || a.Status == AttendanceStatus.Late));
            var activeEmployees = attendance.Count(a => a.Date == today && a.Status != AttendanceStatus.Absent);

            return $"""
            You are an AI business assistant for a company using NexaFlow ERP system.
            Today's date: {DateTime.Now:dddd, MMMM dd, yyyy}

            CURRENT BUSINESS DATA:
            ── Inventory ──
            • Total products: {totalProducts}
            • Low stock alerts: {lowStockProducts}

            ── Attendance ──
            • Present today: {presentToday}
            • Active employees tracked today: {activeEmployees}

            INSTRUCTIONS:
            - Answer questions based on the data above only
            - Be concise and clear
            - If asked about data not in the context, say you don't have that information
            - Support both Arabic and English
            - Format numbers with thousands separator
            - Keep responses under 150 words
            """;
        }
    }
}
