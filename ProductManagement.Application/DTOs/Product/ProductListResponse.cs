using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagement.Application.DTOs.Product
{
    public class ProductListResponse
    {
        public IEnumerable<ProductResponse> Products { get; set; } = new List<ProductResponse>();
        public int TotalRecords { get; set; }
    }
}
