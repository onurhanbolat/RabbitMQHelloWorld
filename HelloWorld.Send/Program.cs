using RabbitMQ.Client;

namespace HelloWorld.Send;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Press [Enter] to send message...");
        Console.ReadLine();
        var factory = new ConnectionFactory();  
        factory.HostName = "localhost"; 
        factory.Port = 5672;
        factory.UserName="guest";
        factory.Password="guest";

        using var connection = factory.CreateConnection(); // Bağlantı oluşturma
        using var channel = connection.CreateModel(); // Kanal oluşturma

        channel.QueueDeclare(queue: "hello", // Kuyruk adı
                             durable: false, // Kuyruğun hafızada mı yoksa diskte mi tutulacağını belirler.
                             exclusive: false, // Kuyruğun sadece bu bağlantı için mi kullanılacağını belirler.
                             autoDelete: false, // Kuyruğun otomatik olarak silinip silinmeyeceğini belirler.
                             arguments: null); // Kuyruğa ait özel argümanlar.

        string message = "Hello World!";    // Gönderilecek mesaj
        var body = System.Text.Encoding.UTF8.GetBytes(message);     // Mesajı baytlara dönüştürme
        channel.BasicPublish(exchange: "",  // Exchange adı, boş bırakılırsa doğrudan kuyruğa gönderilir.
                             routingKey: "hello",   // Routing key, mesajın hangi kuyruğa gideceğini belirler.
                             basicProperties: null,    // Mesajın özellikleri, null ise varsayılan kullanılır.
                             body: body);   // Gönderilecek mesajın baytları

        Console.WriteLine($"[*] Send {message}");

        Console.WriteLine("Press [Enter] to exit.");
        Console.ReadLine(); 
    }
}
