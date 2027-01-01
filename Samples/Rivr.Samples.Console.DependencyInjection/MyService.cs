using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Rivr.Core;
using Rivr.Core.Models.Orders;

namespace Rivr.Samples.Console.DependencyInjection;

public class MyService(IClient client, ILogger<MyService> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Checking API health (unauthenticated)");
        var health = await client.GetHealthAsync();
        logger.LogInformation("Result: {Message}", health.Message);


        logger.LogInformation("Checking API health (authenticated)");
        var healthAsPlatform = await client
            .AsPlatform()
            .GetHealthSecureAsync(cancellationToken);
        logger.LogInformation("Result: {Message}", healthAsPlatform.Message);


        logger.LogInformation("Getting merchants");
        var merchantsResponse = await client
            .AsPlatform()
            .GetMerchantsAsync(cancellationToken);


        logger.LogInformation("Merchants:");
        foreach (var merchant in merchantsResponse.Merchants)
        {
            logger.LogInformation("\t- {MerchantName}", merchant.Name);
        }


        var merchantId = merchantsResponse.Merchants.First().Id;

        logger.LogInformation("Checking API health (on behalf of merchant)");
        var healthOnBehalfOfMerchant = await client
            .AsOrOnBehalfOfMerchant(merchantId)
            .GetHealthSecureAsync();
        logger.LogInformation("Result: {Message}", healthOnBehalfOfMerchant.Message);


        logger.LogInformation("Checking API health (on behalf of merchant)");
        var devices = await client
            .AsOrOnBehalfOfMerchant(merchantId)
            .GetDevicesAsync();

        foreach (var device in devices)
        {
            logger.LogInformation("Device: {DeviceName}", device.Name);
            logger.LogInformation("\t- Id: {DeviceId}", device.Id);
            logger.LogInformation("\t- DeviceUniqueId: {DeviceUniqueId}", device.DeviceUniqueId);
            logger.LogInformation("\t- IsOnline: {IsOnline}", device.IsOnline);
        }


        logger.LogInformation("Creating an order");
        var order = new CreateOrderRequest
        {
            Id = Guid.NewGuid(),
            PersonalNumber = "190001010101",
            Email = "test@example.com",
            Phone = "0700000000",
            Reference = "123456",
            OrderLines =
            [
                new OrderLine
                {
                    Description = "Test Product",
                    Quantity = 1,
                    UnitPriceExclVat = 100,
                    VatPercentage = 0
                }
            ]
        };

        var orderResult = await client
            .AsOrOnBehalfOfMerchant(merchantId)
            .CreateOrderAsync(order);
        logger.LogInformation("Order created with ID: {OrderId}", orderResult.Id);

        logger.LogInformation("Waiting 2 seconds before getting order");
        Thread.Sleep(2000);

        logger.LogInformation("Getting order");
        var orderResponse = await client
            .AsOrOnBehalfOfMerchant(merchantId)
            .GetOrderAsync(orderResult.Id);
        logger.LogInformation("Order ID: {OrderId}", orderResponse.Id);


        logger.LogInformation("Refund order");
        await client
            .AsOrOnBehalfOfMerchant(merchantId)
            .RefundAsync(orderResult.Id);
        logger.LogInformation("Order refunded");


        logger.LogInformation("Press any key to exit");
        System.Console.ReadKey(true);
        Environment.Exit(0);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}