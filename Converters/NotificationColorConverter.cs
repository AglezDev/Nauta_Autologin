using System.Globalization;

namespace NautaAutoLogin.Converters
{
    public class NotificationColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string type)
            {
                return type.ToLower() switch
                {
                    "success" => "#107C10", // Green
                    "error" or "danger" => "#D13438", // Red
                    "warning" => "#FCD116", // Yellow
                    "info" => "#0078D7", // Blue
                    _ => "#0078D7" // Default to blue for info
                };
            }
            return "#0078D7"; // Default color
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}