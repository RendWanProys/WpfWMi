using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Management;

namespace WpfWMi
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void LoadProtocols_Click(object sender, RoutedEventArgs e)
        {
            List<ProtocolInfo> protocols = new List<ProtocolInfo>();
            try
            {
                ManagementObjectSearcher searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_NetworkProtocol");
                foreach (ManagementObject queryObj in searcher.Get())
                {
                    protocols.Add(new ProtocolInfo
                    {
                        Name = queryObj["Name"]?.ToString() ?? "Неизвестно",
                        Description = queryObj["Description"]?.ToString() ?? "Нет описания",
                        Connectionless = Convert.ToBoolean(queryObj["ConnectionlessService"]) ? "Да" : "Нет"
                    });
                }
                ProtocolsGrid.ItemsSource = protocols;
                MainTabControl.SelectedIndex = 0; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void LoadBindings_Click(object sender, RoutedEventArgs e)
        {
            List<BindingInfo> bindings = new List<BindingInfo>();
            try
            {
                ManagementObjectSearcher searcher = new ManagementObjectSearcher(@"root\StandardCimv2", "SELECT * FROM MSFT_NetAdapterBindingSettingData");

                foreach (ManagementObject queryObj in searcher.Get())
                {
                    bool isEnabled = Convert.ToBoolean(queryObj["Enabled"]);

                    bindings.Add(new BindingInfo
                    {
                        AdapterName = queryObj["Name"]?.ToString(),            
                        ProtocolName = queryObj["DisplayName"]?.ToString(),      
                        ComponentID = queryObj["ComponentID"]?.ToString(),      
                        Status = isEnabled ? "Активен" : "Отключен (Устарел / Не используется)" 
                    });
                }
                BindingsGrid.ItemsSource = bindings;
                MainTabControl.SelectedIndex = 1; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка доступа к привязкам. Запустите Visual Studio от имени Администратора!\n\nДетали: " + ex.Message);
            }
        }
    }

    public class ProtocolInfo
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Connectionless { get; set; }
    }

    public class BindingInfo
    {
        public string AdapterName { get; set; }
        public string ProtocolName { get; set; }
        public string ComponentID { get; set; }
        public string Status { get; set; }
    }
}