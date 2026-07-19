using System.Net.Http.Json; // Provides PostAsJsonAsync
using Bogus;
using NBomber.CSharp;

public class CreateCashTransaction
{
    public string Type { get; set; } = string.Empty;
    public decimal Value { get; set; } = 0;
}

class Program
{
    static async Task Main(string[] args)
    {
        using var httpClient = new HttpClient();

        var cashTransactionFaker = new Faker<CreateCashTransaction>()
            .RuleFor(u => u.Value, f => f.Random.Number(5, 200))
            .RuleFor(u => u.Type, f => f.PickRandom("Debit", "Credit"));

        var scenario = Scenario.Create("post_cash_transaction_load_test", async context =>
        {
            var randomPayload = cashTransactionFaker.Generate();

            var response = await Step.Run("create_cash_transaction", context, async () =>
            {
                try
                {
                    var httpResponse = await httpClient.PostAsJsonAsync(
                        "http://localhost:8080/transaction",
                        randomPayload
                    );

                    if (httpResponse.IsSuccessStatusCode)
                    {
                        return Response.Ok();
                    }

                    return Response.Fail(
                        message: $"API returned status code: {httpResponse.StatusCode}",
                        statusCode: httpResponse.StatusCode.ToString()
                    );
                }
                catch (Exception ex)
                {
                    return Response.Fail(message: ex.Message);
                }
            });

            return response;
        })
        .WithLoadSimulations(
            Simulation.Inject(rate: 30, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromMinutes(180))
        );

        NBomberRunner
            .RegisterScenarios(scenario)
            .Run();
    }
}