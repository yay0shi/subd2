using System.ComponentModel.DataAnnotations.Schema; 

namespace subd2.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string Label { get; set; }

        public int IdStatus { get; set; } = 10;

        [ForeignKey("IdStatus")] 
        public OrderStatus? Status { get; set; }

        public int IdClient { get; set; }

        [ForeignKey("IdClient")] 
        public Client? Client { get; set; }

        public decimal Amount { get; set; }
    }
}