using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitectureDemo.Application.DTOs
{
    public class ProductDto
    {
        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
        public int Id { get; set; }
    }
}
