using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using HousingAuthorization.Model;
using HousingAuthorization.Properties;
using HousingAuthorization.Services;
using PasswordLibrary;

namespace HousingAuthorization.Pages
{
    public partial class Autho : Page
    {
        private const int MaxAttempts = 3;
        private const int LockoutSeconds = 30;

        private readonly DispatcherTimer timer = new DispatcherTimer();
        private int failedAttempts;
        private string captchaCode = "";

        public Autho()
        {
            InitializeComponent();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            //осталась ли блокировка с прошлого запуска
            UpdateLockout();
            if (btnEnter.IsEnabled)
                txtLogin.Focus();
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            timer.Stop();
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            if (UpdateLockout())
                return;

            string login = txtLogin.Text.Trim();
            string password = showPassword.IsChecked == true
                ? txtVisiblePassword.Text
                : txtPassword.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                txtMessage.Text = "Введите логин и пароль.";
                return;
            }

            Users user;
            try
            {
                // При первой попытке капча скрыта.
                if (captchaCode.Length != 0 &&
                    !string.Equals(txtCaptcha.Text.Trim(), captchaCode, StringComparison.OrdinalIgnoreCase))
                {
                    RegisterFailure(login, "Неверная CAPTCHA.");
                    return;
                }


                string passwordHash = PasswordHasher.HashPassword(password);
                user = AuthorizationData.FindUser(login, passwordHash);
                if (user == null)
                {
                    RegisterFailure(login, "Неверный логин или пароль.");
                    return;
                }

                if (!CheckSchedule(login))
                    return;

                AuthorizationData.RecordAttempt(login, true, null);
            }
            catch (Exception ex) when (ex is EntityException || ex is SqlException)
            {
                ClearPassword();
                if (btnEnter.IsEnabled)
                    txtMessage.Text = "Ошибка работы с базой ЖКХ.";
                return;
            }

            Page nextPage;
            switch (user.Roles.RoleCode)
            {
                case "Resident":
                    nextPage = new Client(user);
                    break;
                case "Dispatcher":
                    nextPage = new DispatcherPage(user);
                    break;
                case "Admin":
                    nextPage = new AdminPage(user);
                    break;
                default:
                    ClearPassword();
                    txtMessage.Text = "Для этой роли нет страницы.";
                    return;
            }

            ResetForm();
            NavigationService.Navigate(nextPage);
        }

        private void btnEnterGuests_Click(object sender, RoutedEventArgs e)
        {
            ClearPassword();
            try
            {
                if (!CheckSchedule("Guest"))
                    return;

                AuthorizationData.RecordAttempt("Guest", true, null);
                txtMessage.Text = "";
                NavigationService.Navigate(new Client(null));
            }
            catch (Exception ex) when (ex is EntityException || ex is SqlException)
            {
                txtMessage.Text = "Ошибка работы с базой ЖКХ.";
            }
        }

        private bool CheckSchedule(string login)
        {
            if (WorkSchedule.IsWorkingTime(DateTime.Now.TimeOfDay))
                return true;

            // Отказ по времени не считается ошибкой пароля.
            ClearPassword();
            txtMessage.Text = "Доступ запрещен. Рабочее время системы: с 10:00 до 19:00";
            AuthorizationData.RecordAttempt(login, false, "Попытка входа в нерабочее время");
            return false;
        }

        public void ShowShiftEnd()
        {
            txtMessage.Text = "Рабочий день окончен. Сеанс завершен";
        }

        private void RegisterFailure(string login, string reason)
        {
            failedAttempts++;
            ClearPassword();

            if (failedAttempts >= MaxAttempts)
            {
                //сохранение таймера
                Settings.Default.LockoutEndTime = DateTime.UtcNow.AddSeconds(LockoutSeconds).Ticks;
                Settings.Default.Save();
                UpdateLockout();
            }
            else
            {
                ShowCaptcha();
                txtMessage.Text = reason + " Осталось попыток: " + (MaxAttempts - failedAttempts);
            }

            // запись в журнал входов
            AuthorizationData.RecordAttempt(login, false, reason);
        }

        private bool UpdateLockout()
        {
            long endTicks = Settings.Default.LockoutEndTime;
            if (endTicks == 0)
                return false;

            // остаток
            TimeSpan remaining = new DateTime(endTicks, DateTimeKind.Utc) - DateTime.UtcNow;
            if (remaining <= TimeSpan.Zero)
            {
                timer.Stop();
                Settings.Default.LockoutEndTime = 0;
                Settings.Default.Save();
                SetFormEnabled(true);
                ResetForm();
                txtLogin.Focus();
                return false;
            }

            SetFormEnabled(false);
            txtMessage.Text = "Повторный ввод доступен через: " +
                Math.Ceiling(remaining.TotalSeconds) + " сек.";
            if (!timer.IsEnabled)
                timer.Start();
            return true;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateLockout();
        }

        private void SetFormEnabled(bool enabled)
        {
            txtLogin.IsEnabled = enabled;
            txtPassword.IsEnabled = enabled;
            txtVisiblePassword.IsEnabled = enabled;
            showPassword.IsEnabled = enabled;
            txtCaptcha.IsEnabled = enabled;
            btnRefreshCaptcha.IsEnabled = enabled;
            btnEnter.IsEnabled = enabled;
        }

        private void ShowPassword_Changed(object sender, RoutedEventArgs e)
        {
            if (showPassword.IsChecked == true)
            {
                txtVisiblePassword.Text = txtPassword.Password;
                txtPassword.Visibility = Visibility.Collapsed;
                txtVisiblePassword.Visibility = Visibility.Visible;
            }
            else
            {
                txtPassword.Password = txtVisiblePassword.Text;
                txtVisiblePassword.Clear();
                txtVisiblePassword.Visibility = Visibility.Collapsed;
                txtPassword.Visibility = Visibility.Visible;
            }
        }

        private void RefreshCaptcha_Click(object sender, RoutedEventArgs e)
        {
            if (!UpdateLockout())
                ShowCaptcha();
        }

        private void ShowCaptcha()
        {
            string nextCode;
            do
            {
                nextCode = CaptchaGenerator.CreateCode();
            }
            while (nextCode == captchaCode);

            captchaCode = nextCode;
            txtCaptchaCode.Text = captchaCode;
            txtCaptcha.Clear();
            captchaPanel.Visibility = Visibility.Visible;
            txtCaptcha.Focus();
        }

        private void ClearPassword()
        {
            txtPassword.Clear();
            txtVisiblePassword.Clear();
        }

        private void ResetForm()
        {
            failedAttempts = 0;
            txtLogin.Clear();
            ClearPassword();
            showPassword.IsChecked = false;
            txtCaptcha.Clear();
            txtCaptchaCode.Text = "";
            captchaCode = "";
            captchaPanel.Visibility = Visibility.Collapsed;
            txtMessage.Text = "";
        }
    }
}

