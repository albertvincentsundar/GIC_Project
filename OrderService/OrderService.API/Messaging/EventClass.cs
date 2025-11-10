namespace OrderService.API.Messaging
{
    public class EventClass
    {
        public class UserCreatedEvent
        {
            public Guid UserId { get; set; }
            public string UserName { get; set; }
            public string Email { get; set; }
        }

        public class OrderCreatedEvent
        {
            public Guid OrderId { get; set; }
            public Guid UserId { get; set; }
            public string Product { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
        }
    }
}
