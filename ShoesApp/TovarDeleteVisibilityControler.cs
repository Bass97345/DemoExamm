using ShoesApp.Context;
using ShoesApp.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace ShoesApp
{
    class TovarDeleteVisibilityControler : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Good tovar)
            {
                if (tovar.GoodsId != 0)
                {
                    ShoesContext context = new ShoesContext();
                    var orders = context.Orders.Where(o => o.Art.Contains(tovar.Art)).ToList();
                    if (orders.Count() > 0) 
                    {
                     return Visibility.Collapsed;
                    }
                    return Visibility.Visible;
                }
                else return Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

    }
}
