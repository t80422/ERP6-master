using System.Collections.Generic;
using System.Threading.Tasks;
using ERP6.Models;
using ERP6.ViewModels.Vendor;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERP6.Services
{
    public interface IVendorService
    {
        Task<SelectList> GetAccno10List();
        Task InsertAsync(Vendor10 model);
        Task<Vendor10> GetVendorById(string VendorNo);
        Task UpdateAsync(Vendor10 model);
        Task<List<Vendor10>> GetVendorIndexVMAsync(Vendor10 vm);
        Task<List<VendorListItem>> SearchAsync(Vendor10 criteria);
    }
}
