using VyshMarket.Contracts;
using Microsoft.EntityFrameworkCore;

namespace PaymentsService.Infrastructure.Data;

public sealed class PaymentInbox(PaymentsDbContext db, TimeProvider clock)
    : IMessageHandler<PaymentRequested>
{
    public Task HandleAsync(PaymentRequested request, CancellationToken token)
    {
        request.Amount.EnsurePositive();

        return db.Database.ExecuteSqlAsync($"""
            INSERT INTO "Inbox" ("Id", "OrderId", "UserId", "Amount", "ReceivedAt")
            VALUES ({request.MessageId.Value}, {request.OrderId.Value}, {request.UserId.Value},
                    {request.Amount.Value}, {clock.GetUtcNow()})
            ON CONFLICT DO NOTHING
            """, token);
    }
}
