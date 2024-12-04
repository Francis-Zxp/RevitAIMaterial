using System;
using System.Globalization;
using System.Windows.Data;
using RevitAIMaterial.UI.Controls;

namespace RevitAIMaterial.UI.Converters
{
    public class PositionToAngleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is PanelPosition position)
            {
                return position == PanelPosition.Left ? 0 : 180;
            }
            return 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
} 