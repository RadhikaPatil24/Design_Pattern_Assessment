using DI_prob1;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Select notification type (Email/SMS): ");
        string? type = Console.ReadLine();

        Console.WriteLine("Enter your message: ");
        string? message = Console.ReadLine();

        // Manual dependency resolution (no built-in DI container)
        INotificationService notificationService;

        if (type?.Equals("Email", StringComparison.OrdinalIgnoreCase) == true)
        {
            notificationService = new EmailNotification();
        }
        else if (type?.Equals("SMS", StringComparison.OrdinalIgnoreCase) == true)
        {
            notificationService = new SmsNotification();
        }
        else
        {
            Console.WriteLine("Invalid type selected!");
            return;
        }

        // Inject dependency manually
        var sender = new NotificationSender(notificationService);
        sender.Process(message ?? "No message");
    }
}