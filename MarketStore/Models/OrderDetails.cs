namespace MarketStore.Models
{
    public class OrderDetails
    {
        public User User { get; set; }
        public Cart Cart { get; set; }
        public Sailing Order { get; set; }
    }
}
