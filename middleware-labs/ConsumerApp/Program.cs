using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Text;

class Program
{
    static void Main()
    {
        // ✅ Connection to RabbitMQ (matches your Docker credentials)
        var factory = new ConnectionFactory
        {
            HostName = "localhost",   // use "rabbitmq" if running inside another container
            Port = 5672,
            UserName = "rb_user",
            Password = "rb_pass123"
        };

        try
        {
            using var connection = factory.CreateConnection("ConsumerApp");
            using var channel = connection.CreateModel();

            // Declare queue (must match ProducerApp queue)
            channel.QueueDeclare(
                queue: "hello",
                durable: false,
                exclusive: false,
                autoDelete: false
            );

            // Create consumer
            var consumer = new EventingBasicConsumer(channel);
            consumer.Received += (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                Console.WriteLine($"Received: {message}");
            };

            // Start consuming
            channel.BasicConsume(queue: "hello", autoAck: true, consumer: consumer);

            Console.WriteLine("Waiting for messages. Press Enter to exit...");
            Console.ReadLine(); // keep app running to receive messages
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}