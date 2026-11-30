
using System.Globalization;

namespace u1vva2.Converters
{
    public class MotionStateColorConverter : IValueConverter
    {
        public object? Convert(
            object? value,
            Type targetType,
            object? parameter,
            CultureInfo culture)
        {
            string state = value?.ToString() ?? "";

            if (state == "Nyugalomban")
                return Color.FromArgb("#DDF4E2");

            if (state == "Mozgásban")
                return Color.FromArgb("#FCE4E4");

            return Color.FromArgb("#E9EAF1");
        }

        public object? ConvertBack(
            object? value,
            Type targetType,
            object? parameter,
            CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
