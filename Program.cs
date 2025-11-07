using System;
using NotificationSystemTASK1;

class Program
{
    static void Main()
    {
        Notifier notifier = new Notifier();
        EmailService emailService = new EmailService();
        SMSService smsService = new SMSService();
        PushNotificationService pushService = new PushNotificationService();

        notifier.NotificationEvent += emailService.SendEmail;
        notifier.NotificationEvent += smsService.SendSMS;
        notifier.NotificationEvent += pushService.SendPush;

        Console.WriteLine("Mesaj daxil edin: ");
        string message = Console.ReadLine();

        Console.WriteLine("\n- Bildirisler gonderildi!");
        notifier.SendNotification(message);

        notifier.NotificationEvent -= smsService.SendSMS;
        Console.WriteLine("\n- Sms xidmeti cagrildi. Qalan servislere gonderilir");
        notifier.SendNotification(message);
    
    }

}

