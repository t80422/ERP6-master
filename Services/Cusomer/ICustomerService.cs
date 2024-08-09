using ERP6.Models;
using ERP6.ViewModels.Customer;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Services
{
    public interface ICustomerService
    {
        Task<SelectList> GetSalesListAsync();
        Task<SelectList> GetDriveListAsync();
        Task<SelectList> GetAreaListAsync();
        Task<SelectList> GetPriceTypeListAsync();
        Task<IEnumerable<Cstm10>> GetCustomersAsync();
        Task<Cstm10> GetCustomerByIdAsync(string id);
        Task AddAsync(Cstm10 model);
        Task UpdateAsync(Cstm10 model);
        Task<List<CusListItem>> SearchAsync(Cstm10 criteria);
    }
}
