using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;

namespace goman_wpf_proj_house_management
{
    /// <summary>
    /// Логика взаимодействия для ApplicationsPage.xaml
    /// </summary>
    public partial class ApplicationsPage : Page
    {
        public ApplicationsPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            DataGrid_Main.ItemsSource = HouseManageDBEntities.GetInstance().Applications.ToList();
        }

        private void Button_Create_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AddApplicationPage());
        }

        private void DataGridRow_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var application = DataGrid_Main.SelectedItem as Applications;
            if (application != null)
            {
                NavigationService?.Navigate(new AddApplicationPage(application));
            }
        }

        private void Button_Delete_Click(object sender, RoutedEventArgs e)
        {
            var application = DataGrid_Main.SelectedItem as Applications;
            if (application == null) return;

            if (MessageBox.Show("Вы уверены, что хотите удалить заявку?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

            try
            {
                var db = HouseManageDBEntities.GetInstance();
                db.Applications.Remove(application);
                db.SaveChanges();

                LoadData();
            }
            catch (Exception)
            {
                MessageBox.Show("Произошла ошибка при работе с базой данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void Button_ApplicationsCompletetionHistory_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ApplicationsCompletionHistory());
        }

        private void Button_Addresses_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AddressesPage());
        }

        private void Button_Employees_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new EmployeesPage());
        }
    }
}
