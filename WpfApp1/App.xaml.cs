using System.Configuration;
using System.Data;
using System.Windows;
using ViewModel;
namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var vmManager = new VMManager();
            var viewManager = new ViewManager(vmManager);
            viewManager.Start();
        }
    }

}
