using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DI_prob1
{
    public class EmailNotification : INotificationService
    {
        public void Send(string message)
        {
            Console.WriteLine($"Email sent successfully! Message: {message}");
        }
    }

    public class SmsNotification : INotificationService
    {
        public void Send(string message)
        {
            Console.WriteLine($"SMS sent successfully! Message: {message}");
        }
    }
}
