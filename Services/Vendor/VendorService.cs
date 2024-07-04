using ERP6.Models;
using ERP6.Repositories;
using ERP6.ViewModels.Vendor;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Services
{
    public class VendorService : IVendorService
    {
        private IVendorRep _vendorRep;
        private IAccno10Rep _accno10Rep;

        public VendorService(IVendorRep vendorRep, IAccno10Rep accno10Rep)
        {
            _vendorRep = vendorRep;
            _accno10Rep = accno10Rep;
        }

        public async Task<SelectList> GetAccno10List()
        {
            var accno10s = await _accno10Rep.GetAllAsync();
            var accno10List = accno10s.Select(x => new SelectListItem()
            {
                Text = x.Accno + " " + x.Accname,
                Value = x.Accno
            }).ToList();

            return new SelectList(accno10List, "Value", "Text");
        }

        public async Task<Vendor10> GetVendorById(string VendorNo)
        {
            return await _vendorRep.GetByIdAsync(VendorNo);
        }

        public async Task<List<Vendor10>> GetVendorIndexVMAsync(Vendor10 vm)
        {
            var query = await _vendorRep.GetAllAsync();

            //廠商編號
            if (!string.IsNullOrEmpty(vm.VendorNo))
                query = query.Where(x => x.VendorNo.Contains(vm.VendorNo));

            //統一編號
            if (!string.IsNullOrEmpty(vm.Uniform))
                query = query.Where(x => x.Uniform.Contains(vm.Uniform));

            //廠商簡稱
            if (!string.IsNullOrEmpty(vm.Vename))
                query = query.Where(x => x.Vename.Contains(vm.Vename));

            //公司名稱
            if (!string.IsNullOrEmpty(vm.Company))
                query = query.Where(x => x.Company.Contains(vm.Company));

            //發票抬頭
            if (!string.IsNullOrEmpty(vm.Invocomp))
                query = query.Where(x => x.Invocomp.Contains(vm.Invocomp));

            //電話一
            if (!string.IsNullOrEmpty(vm.Tel1))
                query = query.Where(x => x.Tel1.Contains(vm.Tel1));

            //負責人
            if (!string.IsNullOrEmpty(vm.Boss))
                query = query.Where(x => x.Boss.Contains(vm.Boss));

            //傳真
            if (!string.IsNullOrEmpty(vm.Fax))
                query = query.Where(x => x.Fax.Contains(vm.Fax));

            //電話二
            if (!string.IsNullOrEmpty(vm.Tel2))
                query = query.Where(x => x.Tel2.Contains(vm.Tel2));

            //聯絡人
            if (!string.IsNullOrEmpty(vm.Sales))
                query = query.Where(x => x.Sales.Contains(vm.Sales));

            //行動電話
            if (!string.IsNullOrEmpty(vm.Mobile))
                query = query.Where(x => x.Mobile.Contains(vm.Mobile));

            //LineId
            if (!string.IsNullOrEmpty(vm.LineId))
                query = query.Where(x => x.LineId.Contains(vm.LineId));

            //Email
            if (!string.IsNullOrEmpty(vm.Email))
                query = query.Where(x => x.Email.Contains(vm.Email));

            return query.ToList();
        }

        public async Task InsertAsync(Vendor10 model)
        {
            await _vendorRep.AddAsync(model);
            await _vendorRep.SaveAsync();
        }

        public async Task<List<VendorListItem>> SearchAsync(Vendor10 criteria)
        {
            var query = await _vendorRep.SearchAsync(criteria);

            return query.Select(x => new VendorListItem()
            {
                Name = x.Vename,
                VendorNo = x.VendorNo,
            }).ToList();
        }

        public async Task UpdateAsync(Vendor10 model)
        {
            _vendorRep.Update(model);
            await _vendorRep.SaveAsync();
        }
    }
}
