using System.Linq;
using System.Windows.Controls;

namespace goman_wpf_proj_house_management
{
    /// <summary>
    /// Логика взаимодействия для EmployeesPage.xaml
    /// </summary>
    public partial class EmployeesPage : Page
    {
        public EmployeesPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            DataGrid_Main.ItemsSource = HouseManageDBEntities.GetInstance().Employees.ToList();
        }
    }
}
