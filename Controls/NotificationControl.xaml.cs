using System.Collections.ObjectModel;
using System.Windows.Input;
using NautaAutoLogin.Models;

namespace NautaAutoLogin.Controls;

public partial class NotificationControl : ContentView
{
    public static readonly BindableProperty NotificationsProperty =
        BindableProperty.Create(
            nameof(Notifications),
            typeof(ObservableCollection<Notification>),
            typeof(NotificationControl),
            default(ObservableCollection<Notification>),
            BindingMode.TwoWay);

    public ObservableCollection<Notification> Notifications
    {
        get => (ObservableCollection<Notification>)GetValue(NotificationsProperty);
        set => SetValue(NotificationsProperty, value);
    }

    public ICommand CloseNotificationCommand { get; }

    public NotificationControl()
    {
        InitializeComponent();
        
        Notifications = new ObservableCollection<Notification>();
        CloseNotificationCommand = new Command<Notification>(CloseNotification);
        
        BindableLayout.SetItemsSource(NotificationsContainer, Notifications);
    }

    private void CloseNotification(Notification notification)
    {
        if (notification != null && Notifications.Contains(notification))
        {
            Notifications.Remove(notification);
        }
    }

    public void AddNotification(string message, string type = "info", bool dismissible = true)
    {
        var notification = new Notification
        {
            Message = message,
            Type = type,
            IsDismissible = dismissible,
            Timestamp = DateTime.Now
        };

        // Add to the beginning of the list so new notifications appear on top
        Notifications.Insert(0, notification);

        // Auto-remove after 5 seconds regardless of dismissible status
        Task.Delay(5000).ContinueWith(_ =>
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                if (Notifications.Contains(notification))
                {
                    Notifications.Remove(notification);
                }
            });
        });
    }
}