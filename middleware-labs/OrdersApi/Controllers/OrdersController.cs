using Microsoft.AspNetCore.Mvc;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    [HttpPost]
    public IActionResult Post([FromBody] Order order)
    {
           var factory = new ConnectionFactory
        {
            HostName = "localhost",   // use "rabbitmq" if running inside another container
            Port = 5672,
            UserName = "rb_user",
            Password = "rb_pass123"
        };

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();


        channel.QueueDeclare(
            queue: "orders",
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        var json = JsonSerializer.Serialize(order);
        var body = Encoding.UTF8.GetBytes(json);

        channel.BasicPublish(
            exchange: "",
            routingKey: "orders",
            basicProperties: null,
            body: body
        );

        return Accepted(new { status = "queued" });
    }
}

public record Order(int Id, string Product, decimal Price);
