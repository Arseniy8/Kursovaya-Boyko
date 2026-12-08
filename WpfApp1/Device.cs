namespace RepairApp.Models
{
    public class Device
    {
        private int _id;
        private string _type = string.Empty;
        private string _brand = string.Empty;
        private string _model = string.Empty;
        private string _serialNumber = string.Empty;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Type
        {
            get { return _type; }
            set { _type = value ?? string.Empty; }
        }

        public string Brand
        {
            get { return _brand; }
            set { _brand = value ?? string.Empty; }
        }

        public string Model
        {
            get { return _model; }
            set { _model = value ?? string.Empty; }
        }

        public string SerialNumber
        {
            get { return _serialNumber; }
            set { _serialNumber = value ?? string.Empty; }
        }

        public Device()
        {
        }

        public Device(int id, string type, string brand, string model, string serialNumber)
        {
            Id = id;
            Type = type;
            Brand = brand;
            Model = model;
            SerialNumber = serialNumber;
        }

        public override string ToString()
        {
            return Type + " " + Brand + " " + Model + " (S/N: " + SerialNumber + ")";
        }
    }
}