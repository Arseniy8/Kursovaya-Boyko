namespace RepairApp.Models
{
    public enum UserRole
    {
        Администратор,
        Мастер
    }

    public class AppUser
    {
        private string _username = string.Empty;
        private UserRole _role;

        public string Username
        {
            get { return _username; }
            set { _username = value ?? string.Empty; }
        }

        public UserRole Role
        {
            get { return _role; }
            set { _role = value; }
        }

        public AppUser()
        {
        }

        public AppUser(string username, UserRole role)
        {
            Username = username;
            Role = role;
        }
    }
}