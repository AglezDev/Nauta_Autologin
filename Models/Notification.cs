using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace NautaAutoLogin.Models
{
    public class Notification : INotifyPropertyChanged
    {
        private string _message;
        private string _type;
        private bool _isDismissible;

        public string Message
        {
            get => _message;
            set
            {
                if (_message != value)
                {
                    _message = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Type
        {
            get => _type;
            set
            {
                if (_type != value)
                {
                    _type = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsDismissible
        {
            get => _isDismissible;
            set
            {
                if (_isDismissible != value)
                {
                    _isDismissible = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime Timestamp { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}