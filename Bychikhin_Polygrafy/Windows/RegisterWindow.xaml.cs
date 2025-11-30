using System.Windows;

namespace Bychikhin_Polygrafy
{
    public partial class RegisterWindow : Window
    {
        // Код доступа для регистрации новых администраторов
        private const string RegistrationAccessCode = "123456";

        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm())
                return;

            // Здесь можно добавить логику сохранения нового администратора
            // Пока просто закрываем окно с успешным результатом
            MessageBox.Show($"Новый администратор '{UsernameTextBox.Text}' успешно зарегистрирован!",
                          "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }

        private bool ValidateForm()
        {
            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(UsernameTextBox.Text) ||
                string.IsNullOrWhiteSpace(PasswordBox.Password) ||
                string.IsNullOrWhiteSpace(AccessCodeBox.Password))
            {
                ShowError("Заполните все обязательные поля");
                return false;
            }

            // Проверка кода доступа
            if (AccessCodeBox.Password != RegistrationAccessCode)
            {
                ShowError("Неверный код доступа для регистрации");
                return false;
            }

            // Проверка пароля
            if (PasswordBox.Password.Length < 4)
            {
                ShowError("Пароль должен содержать минимум 4 символа");
                return false;
            }

            // Проверка подтверждения пароля
            if (PasswordBox.Password != ConfirmPasswordBox.Password)
            {
                ShowError("Пароли не совпадают");
                return false;
            }

            // Проверка логина
            if (UsernameTextBox.Text.Length < 3)
            {
                ShowError("Логин должен содержать минимум 3 символа");
                return false;
            }

            HideError();
            return true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }

        private void HideError()
        {
            ErrorText.Visibility = Visibility.Collapsed;
        }
    }
}