using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DI_prob1
{
    public class NotificationSender
    {
        private readonly INotificationService _notificationService;

        // Constructor Injection (but manually controlled)
        public NotificationSender(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public void Process(string message)
        {
            _notificationService.Send(message);
        }
    }
}
