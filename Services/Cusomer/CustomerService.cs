using ERP6.Models;
using ERP6.Repositories;
using ERP6.Repositories.Customer;
using ERP6.ViewModels.Customer;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IPepo10Rep _pepo10;
        private readonly IAreaRep _area;
        private readonly IPriceTypeRep _priceType;
        private readonly ICustomerRep _customer;

        public CustomerService(IPepo10Rep pepo10Rep, IAreaRep areaRep,IPriceTypeRep priceTypeRep,ICustomerRep customerRep)
        {
            _pepo10 = pepo10Rep;
            _area = areaRep;
            _priceType = priceTypeRep;
            _customer = customerRep;
        }

        public async Task AddAsync(Cstm10 model)
        {
            try
            {
                await _customer.AddAsync(model);
                await _customer.SaveAsync();
            }
            catch
            {
                throw;
            }
            
        }

        public async Task<SelectList> GetAreaListAsync()
        {
            var data = await _area.GetAllAsync();
            return CreateSelectList(data.Where(x => x.AREA_STATE == 1), x => x.AREA_NAME, x => x.AREA_NAME);
        }

        public async Task<Cstm10> GetCustomerByIdAsync(string id)
        {
            return await _customer.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Cstm10>> GetCustomersAsync()
        {
            return await _customer.GetAllAsync();
        }

        public async Task<SelectList> GetDriveListAsync()
        {
            var data = await _pepo10.GetAllDriversAsync();
            return CreateSelectList(data, x => x.Name, x => x.PeNo);
        }

        public async Task<SelectList> GetPriceTypeListAsync()
        {
            var data = await _priceType.GetAllAsync();
            return CreateSelectList(data.OrderBy(x => x.PT_ID), x => x.PT_VALUE, x => x.PT_VALUE);
        }

        public async Task<SelectList> GetSalesListAsync()
        {
            var data = await _pepo10.GetAllSalesAsync();
            return CreateSelectList(data, x => x.Name, x => x.PeNo);
        }

        public async Task<List<CusListItem>> SearchAsync(Cstm10 criteria)
        {
            var query = await _customer.SearchAsync(criteria);
            return query.Select(x => new CusListItem()
            {
                CoName = x.Coname,
                CoNo = x.CoNo
            }).ToList();
        }

        public async Task UpdateAsync(Cstm10 model)
        {
            try
            {
                _customer.Update(model);
                await _customer.SaveAsync();
            }
            catch
            {
                throw;
            }
        }

        private SelectList CreateSelectList<T>(IEnumerable<T> items, Func<T, string> textSelector, Func<T, string> valueSelector)
        {
            try
            {
                var selectList = items.Select(x => new SelectListItem
                {
                    Text = textSelector(x),
                    Value = valueSelector(x)
                }).ToList();

                return new SelectList(selectList, "Value", "Text");
            }
            catch
            {
                throw;
            }
        }
    }
}
