using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using HousingAuthorization.Pages;

namespace HousingAuthorization
{
    public partial class MainWindow : Window
    {
        private readonly Autho authorizationPage = new Autho();

        public MainWindow()
        {
            InitializeComponent();
            contentFrame.Navigate(authorizationPage);
        }

        private void contentFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (e.Content is Page page)
                pageTitleTextBlock.Text = page.Title;

            btnBack.Visibility = e.Content is Autho ? Visibility.Collapsed : Visibility.Visible;

            if (e.Content is Autho)
            {
                // Убираем страницы предыдущего входа из истории фрейма.
                while (contentFrame.RemoveBackEntry() != null) { }
            }
        }

        private void contentFrame_Navigating(object sender, NavigatingCancelEventArgs e)
        {
            if (e.NavigationMode == NavigationMode.Back || e.NavigationMode == NavigationMode.Forward)
                e.Cancel = true;
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            Logout(false);
        }

        public void Logout(bool shiftEnded)
        {
            if (shiftEnded)
                authorizationPage.ShowShiftEnd();
            contentFrame.Navigate(authorizationPage);
        }
    }
}
