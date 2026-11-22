using System;
using System.Globalization;
using System.Windows.Data;

namespace LocalShare.Converters;

public class BooleanToOnlineTextConverter : IValueConverter
{
    public object Convert(
        object value,
        Type targetType,
        object parameter,
        CultureInfo culture)
    {
        return value is true ? "Online" : "Offline";
    }

    public object ConvertBack(
        object value,
        Type targetType,
        object parameter,
        CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}