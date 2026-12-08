namespace RepairApp.Models
{
    public class Client
    {
        private int _id;
        private string _fullName = string.Empty;
        private string _phone = string.Empty;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string FullName
        {
            get { return _fullName; }
            set { _fullName = value ?? string.Empty; }
        }

        public string Phone
        {
            get { return _phone; }
            set { _phone = value ?? string.Empty; }
        }

        public Client()
        {
        }

        public Client(int id, string fullName, string phone)
        {
            Id = id;
            FullName = fullName;
            Phone = phone;
        }

        public override string ToString()
        {
            return FullName + " (" + Phone + ")";
        }
    }
}