using Avalonia.Controls.Notifications;

namespace PZ.RxAvalonia.Shared.Service;

public class NotificationService(WindowNotificationManager manager)
{
    public void ShowNotification(string title, string message, NotificationType type, int time = 3)
    {
        manager?.Show(new Notification(title, message, type, TimeSpan.FromSeconds(time)));
    }

    public void Error(string message, string? title = null) =>
        ShowNotification(title ?? TranslateService.GetBaseField("Error"), message, NotificationType.Error);
    public void Warning(string message, string? title = null) =>
        ShowNotification(title ?? TranslateService.GetBaseField("Warning"), message, NotificationType.Warning);
    public void Info(string message, string? title = null) =>
        ShowNotification(title ?? TranslateService.GetBaseField("Info") , message, NotificationType.Information);
    public void Success(string message, string? title = null) =>
        ShowNotification(title ?? TranslateService.GetBaseField("Success"), message, NotificationType.Success);
}
