using ConsoleApp16;

Notifier notifier = new();
EmailService emailService = new();
SMSService smsService = new();
PushNotificationService pushService = new();

notifier.Notify += emailService.SendEmail;
notifier.Notify += smsService.SendSMS;
notifier.Notify += pushService.SendPush;

Console.Write("Mesaj daxil edin: ");
string message = Console.ReadLine();
notifier.SendNotification(message);

notifier.Notify -= smsService.SendSMS;

Console.WriteLine("\nSMS cixarildi, yeniden gonderilir");
notifier.SendNotification(message);