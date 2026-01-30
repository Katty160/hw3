using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Domain.Models
{
    public class ToyFilter
    {
        public string? Name { get; set; }
        public bool? Newest { get; set; }
        public bool OrderByAscending { get; set; }

        //pagination
        public int Limit { get; set; }
        public int Offset { get; set; }
    }
}
