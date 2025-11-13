using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Microsoft.Data.Sqlite;
using System;
using System.Text;
using System.Text.Json;

class Program
{
    static void Main()
    {
        // Ensure DB exists
        using (var conn = new SqliteConnection("Data Source=orders.db"))
        {
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Orders (
                    Id INTEGER PRIMARY KEY,
                    Product TEXT,
                    Price REAL
                )";
            cmd.ExecuteNonQuery();
        }

        // RabbitMQ connection
        var factory = new ConnectionFactory
        {
            HostName = "localhost",
            Port = 5672,
            UserName = "rb_user",
            Password = "rb_pass123"
        };

        try
        {
            using var connection = factory.CreateConnection("OrderConsumerApp");
            using var channel = connection.CreateModel();

            // Declare queue
            channel.QueueDeclare(
                queue: "orders",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            // Setup consumer
            var consumer = new EventingBasicConsumer(channel);
            consumer.Received += (model, ea) =>
            {
                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                var order = JsonSerializer.Deserialize<Order>(json);

                using var dbConn = new SqliteConnection("Data Source=orders.db");
                dbConn.Open();
                var cmd = dbConn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO Orders (Id, Product, Price) 
                    VALUES ($id, $product, $price)";
                cmd.Parameters.AddWithValue("$id", order.Id);
                cmd.Parameters.AddWithValue("$product", order.Product);
                cmd.Parameters.AddWithValue("$price", order.Price);
                cmd.ExecuteNonQuery();

                Console.WriteLine($"Saved order {order.Id} : {order.Product} - ${order.Price}");
            };

            channel.BasicConsume(
                queue: "orders",
                autoAck: true,
                consumer: consumer
            );

            Console.WriteLine("Consuming orders... Press Enter to exit.");
            Console.ReadLine();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error connecting to RabbitMQ: " + ex.Message);
        }
    }
}

// Order record
public record Order(int Id, string Product, decimal Price);
