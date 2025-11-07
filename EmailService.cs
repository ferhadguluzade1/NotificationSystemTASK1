using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationSystemTASK1
{
    internal class EmailService
    {
        public void SendEmail(string message)
        {
            Console.WriteLine($"Email notification gonderildi, {message}");
        }
        
       
    }
}
