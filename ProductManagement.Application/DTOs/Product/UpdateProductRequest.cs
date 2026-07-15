using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagement.Application.DTOs.Product
{
    public class UpdateProductRequest
    {
        public string ProductName { get; set; } = string.Empty;
        public string ModifiedBy { get; set; } = string.Empty;
    }
}
