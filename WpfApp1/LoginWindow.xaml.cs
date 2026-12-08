using System.Windows;
using System.Windows.Controls;
using RepairApp.Models;

namespace RepairApp
{
    public partial class LoginWindow : Window
    {
        public AppUser LoggedInUser { get; private set; }

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text.Trim();
            string password = TxtPassword.Password;

            ComboBoxItem roleItem = CmbRole.SelectedItem as ComboBoxItem;
            string roleText = roleItem != null ? roleItem.Content.ToString() : "Администратор";

            if (roleText == "Администратор")
            {
                if (login == "admin" && password == "123")
                {
                    LoggedInUser = new AppUser(login, UserRole.Администратор);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль для администратора.");
                }
            }
            else
            {
                if ((login == "master" || login == "admin") && password == "123")
                {
                    LoggedInUser = new AppUser(login, UserRole.Мастер);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль для мастера.");
                }
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            LoggedInUser = null;
            DialogResult = false;
            Close();
        }
    }
}