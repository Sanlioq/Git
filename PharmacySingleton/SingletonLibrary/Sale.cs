namespace SingletonLibrary
{
    public class Sale
    {
        public int Id { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public double TotalPrice { get; set; }
        public string SaleDate { get; set; } = string.Empty;
    }
}
