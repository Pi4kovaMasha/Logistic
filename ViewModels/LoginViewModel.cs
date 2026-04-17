using System;
using System.Windows;
using Logistic.Commands;
using Logistic.Services;

namespace Logistic.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _authService;
        private string _userName;

        public LoginViewModel()
        {
            _authService = new AuthService();
            LoginCommand = new RelayCommand(x => TryLogin(x as string));
        }

        public event EventHandler LoginSucceeded;

        public string UserName
        {
            get { return _userName; }
            set { SetProperty(ref _userName, value); }
        }

        public RelayCommand LoginCommand { get; }

        public void TryLogin(string password)
        {
            if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Авторизация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var user = _authService.Authenticate(UserName, password);
            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль.", "Авторизация", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            CurrentUserService.Instance.SetCurrentUser(user);

            var handler = LoginSucceeded;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}
