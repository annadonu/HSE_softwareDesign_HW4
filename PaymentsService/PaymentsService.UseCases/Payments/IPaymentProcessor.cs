namespace PaymentsService.UseCases.Payments;

public interface IPaymentProcessor
{
    Task<bool> ProcessNextAsync(CancellationToken token);
}
