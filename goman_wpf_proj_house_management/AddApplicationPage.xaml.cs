using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace goman_wpf_proj_house_management
{
    /// <summary>
    /// Логика взаимодействия для AddApplicationPage.xaml
    /// </summary>
    public partial class AddApplicationPage : Page
    {
        private readonly Applications selected;
        private readonly bool isNew;

        public AddApplicationPage()
        {
            InitializeComponent();

            selected = new Applications();
            isNew = true;

            SetDataContext();
        }

        public AddApplicationPage(Applications selected)
        {
            InitializeComponent();

            this.selected = selected;
            isNew = false;

            SetDataContext();
        }

        private void SetDataContext()
        {
            DataContext = selected;

            var db = HouseManageDBEntities.GetInstance();

            ComboBox_Address.ItemsSource = db.AllAddresses.ToList();
            ComboBox_Employee.ItemsSource = db.Employees.ToList();
            ComboBox_Resident.ItemsSource = db.Residents.ToList();
            ComboBox_Status.ItemsSource = db.ApplicationStatuses.ToList();
        }

        private void Button_Save_Click(object sender, RoutedEventArgs e)
        {
            var errors = new StringBuilder();

            if (ComboBox_Address.SelectedItem == null) errors.AppendLine("Адрес не заполнен!");

            if (!int.TryParse(TextBox_Apartment.Text, out int flatNumber) || flatNumber < 1) errors.AppendLine("Номер квартиры указан неверно!");

            if (ComboBox_Resident.SelectedItem == null) errors.AppendLine("Жилец не указан!");

            if (string.IsNullOrWhiteSpace(TextBox_Phone.Text)) errors.AppendLine("Телефон не заполнен!");

            if (string.IsNullOrWhiteSpace(TextBox_Description.Text)) errors.AppendLine("Описание проблемы не заполнено!");

            if (ComboBox_Employee.SelectedItem == null) errors.AppendLine("Ответственный сотрудник не указан!");

            if (ComboBox_Status.SelectedItem == null) errors.AppendLine("Статус заявки не указан!");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                var db = HouseManageDBEntities.GetInstance();

                if (isNew) db.Applications.Add(selected);

                selected.DateOfCompletion = selected.ApplicationStatuses?.Name == "Завершена" ? DateTime.Now : (DateTime?)null;

                db.SaveChanges();
                NavigationService?.GoBack();
            }
            catch (Exception)
            {
                MessageBox.Show("Произошла ошибка при работе с базой данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
