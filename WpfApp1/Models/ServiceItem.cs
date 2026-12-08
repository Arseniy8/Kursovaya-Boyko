using System;
using System.Globalization;

namespace RepairApp.Models
{
    public abstract class ServiceItem
    {
        private string _name = string.Empty;
        private decimal _cost;
        private int _quantity = 1;

        public string Name
        {
            get { return _name; }
            set { _name = value ?? string.Empty; }
        }

        public decimal Cost
        {
            get { return _cost; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Цена не может быть меньше 0.");
                }
                _cost = value;
            }
        }

        public int Quantity
        {
            get { return _quantity; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Количество должно быть больше 0.");
                }
                _quantity = value;
            }
        }

        public decimal GetItemTotal()
        {
            return _cost * _quantity;
        }

        protected string FormatCost(decimal value)
        {
            return value.ToString("0.00", CultureInfo.InvariantCulture) + " руб.";
        }

        public abstract string GetReceiptLine();
    }
}