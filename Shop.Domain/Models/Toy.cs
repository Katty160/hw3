using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Domain.Models
{
    public class Toy
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }

}
