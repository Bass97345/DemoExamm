using ShoesApp.Context;
using ShoesApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Printing;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace ShoesApp.ViewModels
{
    class EditOrderViewModel : BaseViewModel
    {



        private string _art;

        public string art
        {
            get => _art;
            set
            {
                _art = value;
                _order.Art = value;
                OnPropertyChanged();
            }
        }

        private string _statuse;

        public string statuse
        {
            get => _statuse;
            set
            {
                _statuse = value;
                _order.Statuse = value;
                OnPropertyChanged();
            }
        }

        private string _address;

        public string address
        {
            get => _address;
            set
            {
                _address = value;
                OnPropertyChanged();
            }
        }

        private DateTime _order_date = DateTime.UtcNow;

        public DateTime order_date
        {
            get => _order_date;
            set
            {
                _order_date = value;
                _order.DateZakaza = value.ToUniversalTime();
                OnPropertyChanged();
            }
        }

        private DateTime _ship_date = DateTime.UtcNow;

        public DateTime ship_date
        {
            get => _ship_date;
            set
            {
                _ship_date = value;
                _order.DataDostavki = value.ToUniversalTime();
                OnPropertyChanged();
            }
        }

        private string _title;

        public string title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<Adress> _addresList;

        public ObservableCollection<Adress> addresList
        {
            get => _addresList;
            set
            {
                _addresList = value;
                OnPropertyChanged();
            }
        }

        private int _selectedAddressId;

        public int selectedAddressId
        {
            get => _selectedAddressId;
            set
            {
                _selectedAddressId = value;
                _order.AdressId = _selectedAddressId;
                OnPropertyChanged();
            }
        }


        private List<string> _statusList = new List<string>(["Новый", "Завершен"]);

        public List<string> statusList { get => _statusList; }

        private string _selectedStatus;

        public string selectedStatus
        {
            get => _selectedStatus;
            set
            {
                _selectedStatus = value;
                _order.Statuse = _selectedStatus;
                OnPropertyChanged();
            }
        }

        private Order _order { get; set; }

        public Order orderContainer
        {
            get => _order;
        }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }

        public EditOrderViewModel(int? order_id = null)
        {
            SaveCommand = new RelayCommand(SaveData);
            DeleteCommand = new RelayCommand(DeleteData);

            var context = new ShoesContext();
            addresList = new ObservableCollection<Adress>(context.Adresses.ToList());

            _order = order_id == null ? new Order() : context.Orders.FirstOrDefault(x => x.OrserId == order_id);

            if (order_id == null)
            {
                title = "Создание заказа";
                _order.User = (User)Application.Current.Properties["CurrentUser"];
            }
            else
            {
                title = "Редактирование заказа";
                var order = context.Orders.FirstOrDefault(o => o.OrserId == order_id);
                art = order.Art;
                selectedStatus = order.Statuse;
                selectedAddressId = order.AdressId;
                order_date = order.DateZakaza;
                ship_date = order.DataDostavki;

            } 
        }

        public void DeleteData()
        {
            var context = new ShoesContext();
            if (_order.OrserId == null)
            {
                MessageBox.Show("Заказ не выбран!", "Ошибка");
                foreach (Window w in Application.Current.Windows)
                {
                    if (w is Views.EditOrder)
                    {
                        w .Close();
                    }
                }
                return;
            }
            var result = MessageBox.Show("Вы уверенны что хотите удалить заказ?", "?????", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                context.Orders.Remove(_order);
                context.SaveChanges();
                MessageBox.Show("Заказ удалён", "всё");
                foreach (Window w in Application.Current.Windows)
                {
                    if (w is Views.EditOrder)
                    {
                        w.Close();
                    }
                }
                return;
            }

        }



        public void SaveData()
        {
            var context = new ShoesContext();
            if (_order.OrserId == null)
            {
                context.Orders.Add(_order);
            }
            else
            {
                context.Orders.Update(_order);
            }
            context.SaveChanges();
            MessageBox.Show("Изменения сохранены!", "Успешно");

            foreach (Window w in Application.Current.Windows)
            {
                if (w is Views.EditOrder)
                {
                    w.Close();

                }

            }
        }
    }
}

