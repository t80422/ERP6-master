using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Services
{
    public interface IOutService
    {
        Task<SelectList> GetSalesListAsync();
    }
}
