using System;
using System.Globalization;
using System.Windows.Data;
using RevitAIMaterial.Models;
using RevitAIMaterial.Models.Enums;

namespace RevitAIMaterial.UI.Converters
{
    public class MaterialParameterConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is MaterialType materialType)
            {
                return new MaterialParameters
                {
                    Type = materialType,
                    DisplayName = materialType.ToString(),
                    Description = $"AI Generated {materialType} Material"
                };
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is MaterialParameters parameters)
            {
                return parameters.Type;
            }
            return MaterialType.Other;
        }
    }
} 