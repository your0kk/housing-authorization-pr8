using System.Windows.Controls;
using HousingAuthorization.Model;

namespace HousingAuthorization.Pages
{
    public partial class DispatcherPage : Page
    {
        public DispatcherPage(Users user)
        {
            InitializeComponent();
            profile.SetUser(user);
        }
    }
}
