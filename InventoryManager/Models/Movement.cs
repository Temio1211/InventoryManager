using System;

namespace InventoryManager.Models
{
    public enum MovementType { In, Out }

    public class Movement
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public MovementType Type { get; set; }
        public int Quantity { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public string Comment { get; set; }
    }
}