using Radzen;

namespace PlantillaArquitectura.FrontEnd.UI.Intranet.Shared.Extensions;

public static class NotificationServiceExtensions
{
    /// <summary>
    /// Notify an information message
    /// </summary>
    /// <param name="notificationService"></param>
    /// <param name="message"></param>
    public static void Info(this NotificationService notificationService, string message)
    {
        var title = "Información";
        notificationService.Notify(NotificationSeverity.Info, title, message);
    }

    /// <summary>
    /// Notify a warning message
    /// </summary>
    /// <param name="notificationService"></param>
    /// <param name="message"></param>
    public static void Warning(this NotificationService notificationService, string message)
    {
        var title = "Advertencia";
        notificationService.Notify(NotificationSeverity.Warning, title, message);
    }

    /// <summary>
    /// Notify a success message
    /// </summary>
    /// <param name="notificationService"></param>
    /// <param name="message"></param>
    public static void Success(this NotificationService notificationService, string message)
    {
        var title = "Éxito";
        notificationService.Notify(NotificationSeverity.Success, title, message);
    }

    /// <summary>
    /// Notify an error message
    /// </summary>
    /// <param name="notificationService"></param>
    /// <param name="message"></param>
    public static void Error(this NotificationService notificationService, string message)
    {
        var title = "Error";
        notificationService.Notify(NotificationSeverity.Error, title, message);
    }
}

