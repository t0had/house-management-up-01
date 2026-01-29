using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;

namespace goman_wpf_proj_house_management
{
    /// <summary>
    /// Логика взаимодействия для ApplicationsCompletionHistory.xaml
    /// </summary>
    public partial class ApplicationsCompletionHistory : Page
    {
        private readonly Employees selectAllEmployeesObject = new Employees { FIO = "Все сотрудники" };

        private readonly AllAddresses selectAllAddressesObject = new AllAddresses { Name = "Все адреса" };

        public Employees SelectAllEmployeesObject => selectAllEmployeesObject;

        public AllAddresses SelectAllAddressesObject => selectAllAddressesObject;

        public ApplicationsCompletionHistory()
        {
            InitializeComponent();

            LoadData();
            LoadFilters();
        }

        private void LoadData()
        {
            DataGrid_Main.ItemsSource = HouseManageDBEntities.GetInstance().Applications.Where(a => a.ApplicationStatuses.Name == "Завершена").ToList();
        }

        private void LoadFilters()
        {
            var employees = HouseManageDBEntities.GetInstance().Employees.ToList();
            employees.Add(selectAllEmployeesObject);
            ComboBox_Employee.ItemsSource = employees;

            var addresses = HouseManageDBEntities.GetInstance().AllAddresses.ToList();
            addresses.Add(selectAllAddressesObject);
            ComboBox_Address.ItemsSource = addresses;
        }

        private void ComboBox_Employee_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Filter();
        }

        private void TextBox_Address_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Filter();
        }

        private void Filter()
        {
            List<Applications> list = HouseManageDBEntities.GetInstance().Applications.Where(a => a.ApplicationStatuses.Name == "Завершена").ToList();

            if (ComboBox_Employee.SelectedItem != null && ComboBox_Employee.SelectedItem != selectAllEmployeesObject)
            {
                list = list.Where(a => a.Employees == ComboBox_Employee.SelectedItem).ToList();
            }

            if (ComboBox_Address.SelectedItem != null && ComboBox_Address.SelectedItem != selectAllAddressesObject)
            {
                list = list.Where(a => a.AllAddresses == ComboBox_Address.SelectedItem).ToList();
            }

            DataGrid_Main.ItemsSource = list;
        }
    }
}
