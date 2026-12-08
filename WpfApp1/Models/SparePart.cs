namespace RepairApp.Models
{
    public class SparePart : ServiceItem
    {
        public SparePart()
        {
        }

        public SparePart(string name, decimal cost, int quantity = 1)
        {
            Name = name;
            Cost = cost;
            Quantity = quantity;
        }

        public override string GetReceiptLine()
        {
            return "[Запчасть] " + Name + " x" + Quantity + " — " + FormatCost(GetItemTotal());
        }
    }
}