namespace SCIO.Application.Notifications;

public interface INotificadorPush
{
    Task NotificarAsync(string topico);
}
