using ERP6.Repositories;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Services
{
    public class OutService : IOutService
    {
        private readonly IPepo10Rep _pepo10;

        public OutService(IPepo10Rep pepo10)
        {
            _pepo10 = pepo10;
        }

        public async Task<SelectList> GetSalesListAsync()
        {
            var data = await _pepo10.GetAllSalesAsync();
            return CreateSelectList(data, x => x.Name, x => x.PeNo);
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
