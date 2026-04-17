using System;
using System.Windows;
using Logistic.ViewModels;

namespace Logistic.Views
{
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel _viewModel;

        public LoginWindow()
        {
            InitializeComponent();

            _viewModel = new LoginViewModel();
            _viewModel.LoginSucceeded += ViewModel_LoginSucceeded;
            DataContext = _viewModel;
        }

        private void ViewModel_LoginSucceeded(object sender, EventArgs e)
        {
            var mainWindow = new MainWindow();
            Application.Current.MainWindow = mainWindow;
            mainWindow.Show();
            Close();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.TryLogin(PasswordBox.Password);
        }
    }
}
