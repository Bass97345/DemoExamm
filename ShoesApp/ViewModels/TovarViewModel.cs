using ShoesApp.Context;
using ShoesApp.Models;
using ShoesApp.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ShoesApp.ViewModels
{
    class TovarViewModel : BaseViewModel
    {

        

        private Good _selectedTovar {  get; set; }

        public Good SelectedTovar 
        { 
            get => _selectedTovar;
            set { 
                _selectedTovar = value;
                if (_selectedTovar != null)
                    EditTovar(_selectedTovar.GoodsId);

                OnPropertyChanged();
            }
                
        }


        private string _searchText { get; set; }
        public string searchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                ApplyFilters();
                OnPropertyChanged();
            }
        }

        private string _selectedSupplier { get; set; } = "Все поставщики";
        public string selectedSupplier
        {
            get => _selectedSupplier;
            set
            {
                _selectedSupplier = value;
                ApplyFilters();
                OnPropertyChanged();
            }
        }

        private string _selectedSort { get; set; }
        public string selectedSort
        {
            get => _selectedSort;
            set
            {
                _selectedSort = value;
                ApplyFilters();
                OnPropertyChanged();
            }
        }


        public ObservableCollection<string> suppliers { get; set; }


        private ObservableCollection<Good> _tovary;

        public ObservableCollection<Good> tovary
        {
            get => _tovary;
            set
            {
                _tovary = value;
                OnPropertyChanged();
            }
        }



        private ObservableCollection<Good> _allTovary;

        public TovarViewModel()
        {
            LoadTovar();

            var context = new ShoesContext();
            var supplierList = context.Goods
                .Select(t => t.Supplier)
                .Distinct()
                .OrderBy(s => s)
                .ToList();
            supplierList.Insert(0, "Все поставщики");
            suppliers = new ObservableCollection<string>(supplierList);
        }


        private void EditTovar(int tovar_id)
        {
            var user = (User)Application.Current.Properties["CurrentUser"];
            if (user != null && user.Role == "Администратор")
            {
                EditTovar edittovar = new Views.EditTovar();
                edittovar.DataContext = new EditTovarViewModel(tovar_id);
                edittovar.ShowDialog();
                LoadTovar();
            }
        }


        public void LoadTovar()
        {
            var context = new ShoesContext();
            tovary = new ObservableCollection<Good>(context.Goods.ToList());
            _tovary = tovary;
            foreach (var t in tovary)
            {
                t.GoodsName = $"{t.CategoryGoods} | {t.GoodsName}";
                t.Photo = t.Photo is null ? $"/Resources/Images/picture.png" : $"/Resources/Images/{t.Photo}";
            }
            _allTovary = new ObservableCollection<Good>(tovary);
        }

        private void ApplyFilters()
        {
            var query = _allTovary.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string temp = searchText.ToLower();
                query = query.Where(t =>
                t.Desc.ToLower().Contains(temp) ||
                t.Creator.ToLower().Contains(temp) ||
                t.GoodsName.ToLower().Contains(temp) ||
                t.CategoryGoods.ToLower().Contains(temp));
            }
            if (selectedSupplier != "Все поставщики") 
            {
            query = query.Where(t => t.Supplier == selectedSupplier);
            }

            query = selectedSort switch
            {
                "по возрастанию" => query.OrderBy(t => t.Quantity),
                "по убыванию" => query.OrderByDescending(t => t.Quantity),
                _ => query
            };


            tovary.Clear();
            foreach (var t in query)
            {
                tovary.Add(t);
            }
        }
    }
}
