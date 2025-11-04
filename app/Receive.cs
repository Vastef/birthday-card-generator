using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using AIgenerate;


class Program{
     static async Task Main(){
        var factory = new ConnectionFactory
        {
            HostName = "10.96.83.186",
            Port = 5672,
            UserName = "<RabbitMQ-user>",
            Password = "<RabbitMQ-password"
        };
        using var connection = await factory.CreateConnectionAsync();
        using var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(queue: "MyQueue", durable: true, exclusive: false, autoDelete: false,
            arguments: null);

        Console.WriteLine(" [*] Waiting for messages.");

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            AIHelper.AI(message);
            return Task.CompletedTask;
        };

        await channel.BasicConsumeAsync("MyQueue", autoAck: true, consumer: consumer);

        await Task.Delay(Timeout.Infinite);
    }
}