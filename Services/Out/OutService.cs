using ERP6.Models;
using ERP6.Repositories;
using ERP6.Repositories.Customer;
using ERP6.Repositories.Out10;
using ERP6.Repositories.Out20;
using ERP6.Repositories.USERS;
using ERP6.ViewModels.Out;
using iText.Kernel.Pdf.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using NPOI.HSSF.Record.PivotTable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace ERP6.Services.Out
{
    public class OutService : IOutService
    {
        private readonly IPepo10Rep _pepo10Rep;
        private readonly IOut10Rep _out10Rep;
        private readonly ICustomerRep _customerRep;
        private readonly IAreaRep _areaRep;
        private readonly IOut20Rep _out20Rep;
        private readonly IUserRep _userRep;


        public OutService(IPepo10Rep pepo10, IOut10Rep out10Rep, ICustomerRep customerRep, IAreaRep areaRep, IOut20Rep out20Rep, IUserRep userRep)
        {
            _pepo10Rep = pepo10;
            _out10Rep = out10Rep;
            _customerRep = customerRep;
            _areaRep = areaRep;
            _out20Rep = out20Rep;
            _userRep = userRep;
        }

        public async Task<List<ShippingReportVM>> GetBatchShippingReportDataAsync(BatchPrintVM filter)
        {
            var outNos = await _out10Rep.GetOutNoByBatchPrintFilter(filter);
            var result = new List<ShippingReportVM>();

            foreach (var outNo in outNos)
            {
                var data = await GetShippingReportDataAsync(outNo);
                result.Add(data);
            }

            return result;
        }

        public async Task<IndexVM> GetListAsync()
        {
            var orders = await _out10Rep.GetListItemsAsync();
            var todayOrder = await _out10Rep.GetTodayOrderNoAsync("1");
            var todayReturn = await _out10Rep.GetTodayOrderNoAsync("2");

            return new IndexVM()
            {
                List = orders,
                TodayOrderNo_Start = todayOrder.Item1,
                TodayOrderNo_End = todayOrder.Item2,
                TodayReturnNo_Start = todayReturn.Item1,
                TodayReturnNo_End = todayReturn.Item2
            };
        }

        public async Task<SelectList> GetSalesListAsync()
        {
            var data = await _pepo10Rep.GetAllSalesAsync();
            return CreateSelectList(data, x => x.Name, x => x.PeNo);
        }

        public async Task<ShippingReportVM> GetShippingReportDataAsync(string orderNo)
        {
            try
            {
                var order = await _out10Rep.GetByIdAsync(orderNo);
                var cus = await _customerRep.GetByIdAsync(order.CoNo);
                var area = cus != null ? await _areaRep.GetByNameAsync(cus.AreaNo) : null;
                var orderDetails = await _out20Rep.GetByOrderIdAsync(orderNo);
                var delivery = await _userRep.GetByIdAsync(order.TALLYID);
                Users orderPersonnel;

                if (!string.IsNullOrEmpty(order.EDITID))
                {
                    orderPersonnel = await _userRep.GetByIdAsync(order.EDITID);
                }
                else
                {
                    orderPersonnel = await _userRep.GetByIdAsync(order.Userid);
                }

                var result = new ShippingReportVM()
                {
                    OrderNo = orderNo,
                    CustomerCode = order.CoNo,
                    CustomerName = cus != null ? cus.Coname : "",
                    CustomerAddress = cus != null ? cus.Compaddr : "",
                    CustomerPhone = cus != null ? cus.Tel1 : "",
                    TaxId = cus != null ? cus.Uniform : "",
                    CustomerFax = cus != null ? cus.Fax : "",
                    OrderDate = DateTime.ParseExact(order.OutDate, "yyyyMMdd", null).ToString("yyyy/MM/dd"),
                    DeliverySequence = area != null ? area.AREA_ORDER.ToString() ?? "0" : "0",
                    Region = cus != null ? cus.AreaNo : "",
                    TallyClerk = delivery?.Username,
                    Remarks = order.Memo,
                    OrderPersonnel= orderPersonnel?.Username,
                    Items = orderDetails.Select(x => new ShippingReportItemViewModel()
                    {
                        ProductCode = x.BarCode,
                        ProductName = x.ProductName,
                        Quantity = x.Quantity,
                        Unit = x.Unit,
                        UnitPrice = x.UnitPrice,
                        Discount = x.Discount,
                        Amount = x.Amount,
                        ReferencePrice = x.ReferencePrice,
                        Tax = x.Tax,
                        Remarks = x.Memo,
                        BrokenQty = x.Broken,
                        ExpiredQty = x.Expired,
                        GoodQty = x.Perfect,
                        DealerQty = x.Other
                    }).ToList()
                };

                result.TotalAmount = result.Items.Sum(x => x.Amount);
                result.ReportType = order.OutType;

                return result;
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
