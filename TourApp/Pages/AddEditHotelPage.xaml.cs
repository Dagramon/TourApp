using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TourApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddEditHotelPage.xaml
    /// </summary>
    public partial class AddEditHotelPage : Page
    {
        private Hotel _currentHotel = new Hotel();
        public AddEditHotelPage(Hotel selectedHotel)
        {
            InitializeComponent();

            if (selectedHotel != null)
            {
                _currentHotel = selectedHotel;
                _currentHotel.id = selectedHotel.id;
            }

            DataContext = _currentHotel;
            ComboCountries.ItemsSource = TourBaseKaramovEntities.GetContext().Countries.ToList();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(_currentHotel.Name))
                errors.AppendLine("Укажите название отеля");
            if (_currentHotel.CountOfStar < 1 || _currentHotel.CountOfStar > 5)
                errors.AppendLine("Колличество звёзд - число от 1 до 5");
            if (_currentHotel.Country == null)
                errors.AppendLine("Выберите страну");
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            MessageBox.Show(_currentHotel.id.ToString(), "сообщение");

            if (_currentHotel.id == 0)
            {
                _currentHotel.id = TourBaseKaramovEntities.GetContext().Hotels.Max(h => h.id) + 1;
                TourBaseKaramovEntities.GetContext().Hotels.Add(_currentHotel);
            }
            try
            {
                TourBaseKaramovEntities.GetContext().SaveChanges();
                MessageBox.Show("Информация сохранена");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
    }
}
