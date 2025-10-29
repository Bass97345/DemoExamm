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
    internal class PriceVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
           if(value is int id)
            {
                ShoesContext context = new ShoesContext();
                Good tovar = context.Goods.FirstOrDefault(t => t.GoodsId == id);
                if (tovar.CurDiscount > 0 ) { return Visibility.Visible; }
            }
            
            return Visibility.Visible;
        }



        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    
    
    }
}
