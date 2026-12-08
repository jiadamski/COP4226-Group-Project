namespace BikeStore.Classes
{
    public class OrderTotals
    {
        public decimal Subtotal { get; set; }
        public decimal Tax { get; set; }
        public decimal Shipping { get; set; }

        public decimal TotalDue
        {
            get
            {
                return Subtotal + Tax + Shipping;
            }
        }
    }
}