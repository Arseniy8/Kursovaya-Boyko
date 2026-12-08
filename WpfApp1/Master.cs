namespace RepairApp.Models
{
    public class Master
    {
        private int _id;
        private string _fullName = string.Empty;
        private string _specialization = string.Empty;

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

        public string Specialization
        {
            get { return _specialization; }
            set { _specialization = value ?? string.Empty; }
        }

        public Master()
        {
        }

        public Master(int id, string fullName, string specialization)
        {
            Id = id;
            FullName = fullName;
            Specialization = specialization;
        }

        public override string ToString()
        {
            return FullName + " (" + Specialization + ")";
        }
    }
}