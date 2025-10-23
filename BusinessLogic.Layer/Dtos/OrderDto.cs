using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Layer.Dtos
{
    public class OrderDto
    {
        public Guid Id { get; set; }
        public string CustomerName { get; set; }
        public Guid OwnerId { get; set; }
        public int MealType { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalAfterDiscount { get; set; }
        public Guid CurrencyId { get; set; }
        public int SubtotalState { get; set; }
        public decimal SubtotalBase { get; set; }
        public int StateCode { get; set; }
        public int StatusCode { get; set; }
        public DateTime OrderDate { get; set; }
        public List<OrderItemDto> OrderItems { get; set; } = new List<OrderItemDto>();
    }
}