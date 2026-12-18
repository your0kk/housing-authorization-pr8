using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using HousingAuthorization.Model;
using HousingAuthorization.Services;

namespace HousingAuthorization.Pages
{
    public partial class Profile : UserControl
    {
        private readonly DispatcherTimer timer = new DispatcherTimer();
        private string fullName;

        public Profile()
        {
            InitializeComponent();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += UpdateTime;
        }

        public void SetUser(Users user)
        {
            if (user == null)
            {
                fullName = "гость";
                roleText.Text = "Роль: гость";
                return;
            }

            var account = user.Accounts;
            var parts = new[] { account.LastName, account.FirstName, account.MiddleName };
            // Пропускаем пустое отчество.
            fullName = string.Join(" ", parts.Where(s => !string.IsNullOrWhiteSpace(s))
                                            .Select(s => s.Trim()));
            roleText.Text = "Роль: " + user.Roles.RoleCode;
        }

        private void Profile_Loaded(object sender, RoutedEventArgs e)
        {
            timer.Start();
            UpdateTime(sender, e);
        }

        private void UpdateTime(object sender, EventArgs e)
        {
            TimeSpan now = DateTime.Now.TimeOfDay;
            if (!WorkSchedule.IsWorkingTime(now))
            {
                timer.Stop();
                ((MainWindow)Window.GetWindow(this)).Logout(true);
                return;
            }

            welcomeText.Text = WorkSchedule.GetGreeting(now) + ", " + fullName + "!";
            clockText.Text = now.ToString(@"hh\:mm\:ss");

            // Вычитаем целые секунды, чтобы часы и остаток совпадали.
            TimeSpan left = WorkSchedule.End - new TimeSpan(now.Hours, now.Minutes, now.Seconds);
            leftText.Text = left.ToString(@"hh\:mm\:ss");
        }

        private void Profile_Unloaded(object sender, RoutedEventArgs e)
        {
            timer.Stop();
        }
    }
}
