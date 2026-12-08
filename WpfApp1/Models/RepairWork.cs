namespace RepairApp.Models
{
    public class RepairWork : ServiceItem
    {
        public RepairWork()
        {
        }

        public RepairWork(string name, decimal cost, int quantity = 1)
        {
            Name = name;
            Cost = cost;
            Quantity = quantity;
        }

        public override string GetReceiptLine()
        {
            return "[Работа] " + Name + " x" + Quantity + " — " + FormatCost(GetItemTotal());
        }
    }
}