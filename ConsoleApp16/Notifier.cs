namespace ConsoleApp16;

internal class Notifier
{
    public delegate void NotificationHandler(string message);

    public NotificationHandler Notify;

    public void SendNotification(string message)
    {
        if (Notify != null) Notify(message);
        else Console.WriteLine("Hec bir sey qoshulmayib.");
    }
}
