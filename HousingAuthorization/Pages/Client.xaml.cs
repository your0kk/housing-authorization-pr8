using System.Windows.Controls;
using HousingAuthorization.Model;

namespace HousingAuthorization.Pages
{
    public partial class Client : Page
    {
        public Client(Users user)
        {
            InitializeComponent();
            profile.SetUser(user);
            if (user == null)
            {
                Title = "Гостевой режим";
                description.Text = "Для доступа к лицевому счёту войдите под своим логином.";
            }
            else
                description.Text = "Лицевой счёт № " + user.Accounts.AccountNumber;
        }
    }
}
