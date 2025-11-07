using System;

namespace NotificationSystemTASK1
{
    public delegate void NotificationHandler(string message);
    public class Notifier
    {

        public NotificationHandler NotificationEvent;

        public void SendNotification(string message)
        {
            if (NotificationEvent != null)
                NotificationEvent(message);

        }
        
    }
}
