using ShoesApp.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ShoesApp.Views;

namespace ShoesApp.ViewModels
{
    class AuthViewModel  : BaseViewModel
    {
        private string _login = "94d5ous@gmail.com";
        public string login
        {
            get => _login;
            set
            {
                _login = value;
            }
        }

        private string _password = "uzWC67";
        public string password
        {
            get => _password;
            set
            {
                _password = value;
            }
        }

        public ICommand LoginCommand { get; }

        public ICommand OpenGuestCommand { get; }

        public AuthViewModel()
        {
            LoginCommand = new RelayCommand(OnLogin);
            OpenGuestCommand =  new RelayCommand(OpenGuest);
        }


        public void OpenGuest()
        {
            Window guest = new Guest();
            guest.Show();
        }


        public void OnLogin()
        {
            var context = new ShoesContext();

            var user = context.Users.FirstOrDefault(x => x.Password == password && x.Login == login);

            if (user == null)
            {
                MessageBox.Show("Невверно введён логин или пароль", "Ошибка", MessageBoxButton.OK);
                return;
            }
            Application.Current.Properties["CurrentUser"] = user;

            Window menu = new Views.Menu();
            menu.Show();
            foreach(Window w in Application.Current.Windows)
            {
                if (w is not Views.Menu)
                {
                    w.Close();
                }
            }
            

        }

    }
}
