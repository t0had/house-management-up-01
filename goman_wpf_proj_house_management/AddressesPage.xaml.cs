using System.Linq;
using System.Windows.Controls;

namespace goman_wpf_proj_house_management
{
    /// <summary>
    /// Логика взаимодействия для AddressesPage.xaml
    /// </summary>
    public partial class AddressesPage : Page
    {
        public AddressesPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            DataGrid_Main.ItemsSource = HouseManageDBEntities.GetInstance().AllAddresses.ToList();
        }
    }
}
