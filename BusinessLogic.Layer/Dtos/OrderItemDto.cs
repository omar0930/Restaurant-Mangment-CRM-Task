using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Layer.Dtos
{
    public class OrderItemDto
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public MenuItemDto MenuItem { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
    }

}
