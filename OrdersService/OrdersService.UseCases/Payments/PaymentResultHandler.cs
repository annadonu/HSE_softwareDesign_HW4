using VyshMarket.Contracts;
using OrdersService.UseCases.Data;

namespace OrdersService.UseCases.Payments;

public sealed class PaymentResultHandler(IDataContext data) : IMessageHandler<PaymentCompleted>
{
    public async Task HandleAsync(PaymentCompleted result, CancellationToken token)
    {
        var order = await data.FindAsync(result.OrderId, token)
            ?? throw new NotFoundException("Заказ не найден.");

        order.ApplyPayment(result.IsSuccessful);
        await data.SaveAsync(token);
    }
}
