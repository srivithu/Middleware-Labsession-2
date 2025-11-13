using RabbitMQ.Client;
using System;
using System.Text;

class Program
{
    static void Main()
    {
        var factory = new ConnectionFactory
        {
            HostName = "localhost", // or use your Docker container's IP if needed
            Port = 5672,
            UserName = "rb_user",   // matches docker-compose
            Password = "rb_pass123"
        };

        try
        {
            using var connection = factory.CreateConnection("ProducerApp");
            using var channel = connection.CreateModel();

            channel.QueueDeclare(
                queue: "hello",
                durable: false,
                exclusive: false,
                autoDelete: false
            );

            for (int i = 1; i <= 10; i++)
            {
                string message = $"Message {i}";
                var body = Encoding.UTF8.GetBytes(message);

                channel.BasicPublish(
                    exchange: "",
                    routingKey: "hello",
                    basicProperties: null,
                    body: body
                );

                Console.WriteLine($"Sent: {message}");
            }

            Console.WriteLine("All messages sent successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}