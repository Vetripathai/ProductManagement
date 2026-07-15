using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagement.Application.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(string username);
    }
}
