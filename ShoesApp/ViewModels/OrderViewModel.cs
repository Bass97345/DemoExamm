using Microsoft.EntityFrameworkCore;
using ShoesApp.Context;
using ShoesApp.Models;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace ShoesApp.ViewModels
{
    class OrderViewModel : BaseViewModel
    {
        private ObservableCollection<Order> _orders;

        public ObservableCollection<Order> orders
        {
            get => _orders;
            set
            {
                _orders = value;
                OnPropertyChanged();
            }
        }

        private OrederView _selectedOrder;

        public OrederView SelectedOrder
        {
            get => _selectedOrder;
            set
            {
                _selectedOrder = value;
                if (SelectedOrder != null)
                EditOrder(int.Parse(_selectedOrder.Id));
                OnPropertyChanged();
            }
        }



        public class OrederView
        {
            public string Id { get; set; }
            public string address { get; set; }
            public string art { get; set; }
            public string oreder_data { get; set; }
            public string ship_date { get; set; }
            public string status { get; set; }
        }

        public ObservableCollection<OrederView> data { get; set; }


        public OrderViewModel()
        {
            LoadOrders();

        }


        public void EditOrder(int order_id)
        {
            var user = (User)Application.Current.Properties["CurrentUser"];
            if (user != null && user.Role == "Администратор")
            {
                var w = new Views.EditOrder();
                w.DataContext = new EditOrderViewModel(order_id);
                w.ShowDialog();
                LoadOrders();
            }
        }

        public void LoadOrders()
        {
            var context = new ShoesContext();
            data = new ObservableCollection<OrederView>(context.Orders
                .Include(x => x.Adress)
                .Select(x => new OrederView
                {
                    Id = x.OrserId.ToString(),
                    address = x.Adress.Name,
                    art = x.Art,
                    oreder_data = x.DateZakaza.ToString("dd.MM.yyyy"),
                    ship_date = x.DataDostavki.ToString("dd.MM.yyyy"),
                    status = x.Statuse
                })
                .OrderBy(x => x.Id)
                .ToList());
        }

    }
}
