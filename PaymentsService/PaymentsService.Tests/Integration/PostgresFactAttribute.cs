using Xunit;

namespace PaymentsService.Tests.Integration;

public sealed class PostgresFactAttribute : FactAttribute
{
    public const string Variable = "VYSHMARKET_TEST_POSTGRES";

    public PostgresFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(Variable)))
        {
            Skip = $"Для тестов PostgreSQL укажите строку подключения в {Variable}.";
        }
    }
}
