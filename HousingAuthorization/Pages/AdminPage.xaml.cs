using System.Windows.Controls;
using HousingAuthorization.Model;

namespace HousingAuthorization.Pages
{
    public partial class AdminPage : Page
    {
        public AdminPage(Users user)
        {
            InitializeComponent();
            profile.SetUser(user);
        }
    }
}
