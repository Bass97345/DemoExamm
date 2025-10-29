using Microsoft.Win32;
using ShoesApp.Context;
using ShoesApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace ShoesApp.ViewModels
{
    internal class EditTovarViewModel : BaseViewModel
    {

        private int _id {  get; set; }
        public int id
        {
            get => _id;
            set
            {
                _id = value;
                selectedTovar.GoodsId = value;
                OnPropertyChanged();
            }
        }

        private string _art { get; set; }
        public string art
        {
            get => _art;
            set
            {
                _art = value;
                selectedTovar.Art = value;
                OnPropertyChanged();
            }
        }


        private string _name { get; set; }
        public string name
        {
            get => _name;
            set
            {
                _name = value;
                selectedTovar.GoodsName = value;
                OnPropertyChanged();
            }
        }
        

 private string _description { get; set; }
        public string description
        {
            get => _description;
            set
            {
                _description = value;
                selectedTovar.Desc = value;
                OnPropertyChanged();
            }
        }

        private string _supplier { get; set; }
        public string supplier
        {
            get => _supplier;
            set
            {
                _supplier = value;
                selectedTovar.Supplier = value;
                OnPropertyChanged();
            }
        }


        private int _price { get; set; }
        public int price
        {
            get => _price;
            set
            {
                _price = value;
                selectedTovar.Price = value;
                OnPropertyChanged();
            }
        }

        private string _dim { get; set; }
        public string dim
        {
            get => _dim;
            set
            {
                _dim = value;
                selectedTovar.Dimmenshion = value;
                OnPropertyChanged();
            }
        }
        private int _quantity { get; set; }
        public int quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                selectedTovar.Quantity = value;
                OnPropertyChanged();
            }
        }

        private int _discount { get; set; }
        public int discount
        {
            get => _discount;
            set
            {
                _discount = value;
                selectedTovar.CurDiscount = value;
                OnPropertyChanged();
            }
        }




        private List<string> _categoryList = new List<string>(["Мужская обувь", "Женская обувь"]);

        public List<string> categoryList { get => _categoryList; }

        private string _selectedCategory;

        public string selectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                selectedTovar.CategoryGoods = value;
                OnPropertyChanged();
            }
        }

        private string _selectedCreator { get; set; }

        public string selectedCreator
        {
            get => _selectedCreator;
            set
            {
                _selectedCreator = value;
                selectedTovar.Creator = value;
                OnPropertyChanged();
            }
        }


        private List<string> _creatorList {  get; set; }
        public List<string> creatorList
        {
            get => _creatorList;
            set
            {
                _creatorList = value;
                OnPropertyChanged();
            }
        }

        private string _imagePath {  get; set; } = $"/Resources/Images/picture.png";

        public string imagePath
        {
            get => _imagePath;
            set
            {
                _imagePath = value;
                OnPropertyChanged();
            }
        }

       public Good selectedTovar { get; }


        
        public ICommand SelectImageCommand { get;}

        public ICommand DeleteTovarCommand {  get; }

        public ICommand SaveTovarCommand { get; }

        public EditTovarViewModel(int? tovar_id = null)
        {
            var context = new ShoesContext();
            creatorList = context.Goods
                .Select(x => x.Creator)
                .Distinct()
                .OrderBy(x => x)
                .ToList();
            
            SelectImageCommand = new RelayCommand(SelectImage);
            DeleteTovarCommand = new RelayCommand(DeleteTovar);
            SaveTovarCommand = new RelayCommand(SaveTovar);


            var tovar = tovar_id == null ? new Good() : context.Goods.FirstOrDefault(t => t.GoodsId == tovar_id);
            selectedTovar = tovar;
            if (tovar != null) 
            {
                id = tovar.GoodsId;
                art = tovar.Art;
                description = tovar.Desc;
                price = tovar.Price;
                discount = tovar.CurDiscount;
                name = tovar.GoodsName;
                supplier = tovar.Supplier;
                dim = tovar.Dimmenshion;
                selectedCategory = tovar.CategoryGoods;
                selectedCreator = tovar.Creator;
                imagePath = tovar.Photo = tovar.Photo is null ? $"/Resources/Images/picture.png" : tovar.Photo;
                
            }
        }

        private void DeleteTovar()
        {
            ShoesContext context = new ShoesContext();
            if (selectedTovar.GoodsId != 0)
            {
                var result = MessageBox.Show("Вы точно хотите удалить товар?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Asterisk);
                if (result == MessageBoxResult.Yes) 
                {
                    context.Goods.Remove(selectedTovar);
                    context.SaveChanges();
                    MessageBox.Show("Думайте");
                    foreach (Window w in Application.Current.Windows)
                    {
                        if (w is Views.EditTovar)
                        {
                            w.Close();
                        }
                    }
                    return;
                }
            }
        }

        private void SaveTovar()
        {
            ShoesContext context = new ShoesContext();
            if (selectedTovar.GoodsId != null)
            {
                context.Goods.Update(selectedTovar);
                MessageBox.Show("Успех!", "Успех!");
            }
            else 
            {
                context.Goods.Add(selectedTovar);
                MessageBox.Show("Успех!", "Успех!");
            }
            context.SaveChanges();
            foreach (Window w in Application.Current.Windows)
            {
                if (w is Views.EditTovar)
                {
                    w.Close();
                }
            }

        }

        private void SelectImage()
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Изображения | *.jpg;*.jpeg;*.png | Все файлы | *.*",
                Title = "Выберите изображение товара"
            };

            if (dlg.ShowDialog() == true) 
            {
                string imageDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources\\Images");
                Directory.CreateDirectory(imageDir);
                string fileName = Path.GetFileName(dlg.FileName);
                string newPath = Path.Combine(imageDir, fileName);
                File.Copy(dlg.FileName, newPath, overwrite: true);

                imagePath = newPath;
                selectedTovar.Photo = imagePath;


            }
        }

    }
}
