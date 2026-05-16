using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;   
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using InventoryManager.Models;

namespace InventoryManager
{
    public class MovementTypeToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is MovementType)
            {
                MovementType type = (MovementType)value;
                if (type == MovementType.In)
                    return Brushes.Green;
                else
                    return Brushes.Red;
            }
            return Brushes.Black;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}