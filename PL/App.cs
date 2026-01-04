using BlApi;
using System.Windows;

namespace PL
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            Factory.Get().Admin.InitializeDB();

            new Login().Show();
        }
    }
}
