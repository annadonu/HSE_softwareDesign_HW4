using VyshMarket.Contracts;
using PaymentsService.Models.Payments;
using PaymentsService.UseCases.Data;

namespace PaymentsService.UseCases.Payments;

public sealed class PaymentProcessor(IDataContext data, TimeProvider clock) : IPaymentProcessor
{
    public async Task<bool> ProcessNextAsync(CancellationToken token)
    {
        var processed = false;

        await data.ExecuteAsync(async () =>
        {
            var request = await data.TakeNextAsync(token);
            if (request == null)
            {
                return;
            }

            var account = await data.LockAsync(request.UserId, token);
            var payment = new Payment(request, account, clock.GetUtcNow());
            var success = payment.Status == PaymentStatus.Succeeded;
            var result = new PaymentCompleted(
                new MessageId(Guid.NewGuid()),
                request.OrderId,
                success,
                success ? null : payment.Status.ToString());

            data.Complete(payment, result);
            processed = true;
        }, token);

        return processed;
    }
}
