using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ERP6.Models;
using X.PagedList;
using ERP6.ViewModels.Customer;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using ERP6.Services;

namespace ERP6.Controllers
{
    /// <summary>
    /// C202_客戶基本資料檔
    /// </summary>
    public class CustomerController : Controller
    {
        private readonly EEPEF01Context _context;
        private ICustomerService _service;
        private const string PrimaryKeyConstraintErrorMessage = "違反 PRIMARY KEY 條件約束";
        private const string DuplicateCustomerNumberErrorMessage = "重複的客戶編號";

        public CustomerController(EEPEF01Context context, ICustomerService customerService)
        {
            _context = context;
            _service = customerService;
        }

        /// <summary>
        /// 客戶首頁
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Index(CustomerIndexViewModel vm)
        {
            try
            {
                #region SelectList

                //區域類別
                ViewBag.Area = new SelectList(_context.STO_AREA.Where(x => x.AREA_STATE == 1).ToList(), "AREA_NAME", "AREA_NAME", string.Empty);

                //業務人員
                ViewBag.BusinessList = new SelectList(_context.Pepo10.Where(x => x.Dep == "業務部").ToList(), "PeNo", "Name", string.Empty);

                //司機人員
                ViewBag.DriverList = new SelectList(_context.Pepo10.Where(x => x.Posi == "司機").ToList(), "PeNo", "Name", string.Empty);

                //客戶類別
                var orderStatsList = new List<SelectListItem>()
                {
                   new SelectListItem {Text="請選擇", Value="" },
                   new SelectListItem {Text="銷付", Value="1" },
                   new SelectListItem {Text="進付", Value="2" },
                };

                ViewBag.CusTypeList = new SelectList(orderStatsList, "Value", "Text", string.Empty);

                //結帳日期
                var dlienList = new List<SelectListItem>()
                {
                   new SelectListItem {Text="請選擇", Value="" },
                   new SelectListItem {Text="15", Value="15" },
                   new SelectListItem {Text="20", Value="20" },
                   new SelectListItem {Text="25", Value="25" },
                   new SelectListItem {Text="月底", Value="月底" },
                   new SelectListItem {Text="21", Value="21" },
                   new SelectListItem {Text="31", Value="31" },
                };

                ViewBag.DlienList = new SelectList(dlienList, "Value", "Text", string.Empty);

                //稅別
                var taxTypeList = new List<SelectListItem>()
                {
                   new SelectListItem {Text="請選擇", Value="" },
                   new SelectListItem {Text="零稅", Value="0" },
                   new SelectListItem {Text="外加", Value="1" },
                   new SelectListItem {Text="內含", Value="2" },
                };

                ViewBag.TaxTypeList = new SelectList(taxTypeList, "Value", "Text", string.Empty);

                //單價列印
                var printPriceList = new List<SelectListItem>()
                {
                   new SelectListItem {Text="請選擇", Value="" },
                   new SelectListItem {Text="是", Value="Y" },
                   new SelectListItem {Text="否", Value="N" },
                };

                ViewBag.PrintPriceList = new SelectList(printPriceList, "Value", "Text", string.Empty);

                ViewBag.PriceTypeList = new SelectList(_context.PriceType.OrderBy(x => x.PT_ID).ToList(), "PT_VALUE", "PT_TEXT", string.Empty);

                //計價幣別
                var ntusList = new List<SelectListItem>()
                {
                   new SelectListItem {Text="請選擇", Value="" },
                   new SelectListItem {Text="NTD", Value="NTD" },
                };

                ViewBag.NtusList = new SelectList(ntusList, "Value", "Text", string.Empty);

                //付款銀行
                ViewBag.Paybank = new SelectList(_context.Phase20.Where(x => x.Whereuse == "付款銀行").ToList(), "Phase", "Phase", string.Empty);

                #endregion

                var CSTMList = await _context.Cstm10.Select(x => new CustomerList
                {
                    CoNo = x.CoNo,
                    Coname = x.Coname ?? "",
                    Company = x.Company ?? "",
                    Invocomp = x.Invocomp ?? "",
                    Dlien = x.Dlien,
                    Fax = x.Fax ?? "",
                    PrintPrice = x.PrintPrice,
                    Boss = x.Boss ?? "",
                    Sales = x.Sales ?? "",
                    Memo = x.Memo ?? "",
                    TaxType = x.TaxType,
                    Tel1 = x.Tel1 ?? "",
                    Tel2 = x.Tel2 ?? "",
                    Uniform = x.Uniform ?? "",
                    Compaddr = x.Compaddr ?? "",
                    Sendaddr = x.Sendaddr ?? "",
                    Payaccount = x.Payaccount ?? "",
                    Paybank = x.Paybank,
                    Email = x.Email ?? "",
                    Www = x.Www ?? "",
                    Prenotget = x.Prenotget,
                    Total1 = x.Total1,
                    Tax = x.Tax,
                    Total2 = x.Total2,
                    YesGet = x.YesGet,
                    SubTot = x.SubTot,
                    NotGet = x.NotGet,
                    PeNo = x.PeNo,
                    Product = x.Product ?? "",
                    AreaNo = x.AreaNo,
                    Payment = x.Payment ?? "",
                    ChehkDay = x.ChehkDay,
                    Ntus = x.Ntus,
                    Taxrate = x.Taxrate,
                    Mobile = x.Mobile ?? "",
                    Discount = x.Discount,
                    CusType = x.CusType,
                    PriceType = x.PriceType,
                    DriveNo = x.DriveNo,
                    ParentId = x.ParentId ?? _context.Cstm10.Where(x => x.CoNo == x.ParentId).First().Coname,
                }).ToListAsync();

                //搜尋條件(客戶)
                if (vm.IsSearch)
                {
                    //客戶編號
                    if (!string.IsNullOrEmpty(vm.CoNo))
                        CSTMList = await CSTMList.Where(x => x.CoNo.Contains(vm.CoNo)).ToListAsync();

                    //統一編號
                    if (!string.IsNullOrEmpty(vm.Uniform))
                        CSTMList = await CSTMList.Where(x => x.Uniform.Contains(vm.Uniform)).ToListAsync();

                    //客戶類別
                    if (!string.IsNullOrEmpty(vm.CusType))
                        CSTMList = await CSTMList.Where(x => x.CusType == vm.CusType).ToListAsync();

                    //客戶簡稱
                    if (!string.IsNullOrEmpty(vm.Coname))
                        CSTMList = await CSTMList.Where(x => x.Coname.Contains(vm.Coname)).ToListAsync();

                    //公司名稱
                    if (!string.IsNullOrEmpty(vm.Company))
                        CSTMList = await CSTMList.Where(x => x.Company.Contains(vm.Company)).ToListAsync();

                    //發票抬頭
                    if (!string.IsNullOrEmpty(vm.Invocomp))
                        CSTMList = await CSTMList.Where(x => x.Invocomp.Contains(vm.Invocomp)).ToListAsync();

                    //結帳日期
                    if (!string.IsNullOrEmpty(vm.Dlien))
                        CSTMList = await CSTMList.Where(x => x.Dlien == vm.Dlien).ToListAsync();

                    //電話一
                    if (!string.IsNullOrEmpty(vm.Tel1))
                        CSTMList = await CSTMList.Where(x => x.Tel1.Contains(vm.Tel1)).ToListAsync();

                    //負責人
                    if (!string.IsNullOrEmpty(vm.Boss))
                        CSTMList = await CSTMList.Where(x => x.Boss.Contains(vm.Boss)).ToListAsync();

                    //傳真
                    if (!string.IsNullOrEmpty(vm.Fax))
                        CSTMList = await CSTMList.Where(x => x.Fax.Contains(vm.Fax)).ToListAsync();

                    //負責業務
                    if (!string.IsNullOrEmpty(vm.PeNo))
                        CSTMList = await CSTMList.Where(x => x.PeNo == vm.PeNo).ToListAsync();

                    //電話二
                    if (!string.IsNullOrEmpty(vm.Tel2))
                        CSTMList = await CSTMList.Where(x => x.Tel2.Contains(vm.Tel2)).ToListAsync();

                    //聯絡人
                    if (!string.IsNullOrEmpty(vm.Sales))
                        CSTMList = await CSTMList.Where(x => x.Sales.Contains(vm.Sales)).ToListAsync();

                    //行動電話
                    if (!string.IsNullOrEmpty(vm.Mobile))
                        CSTMList = await CSTMList.Where(x => x.Mobile.Contains(vm.Mobile)).ToListAsync();

                    //司機
                    if (!string.IsNullOrEmpty(vm.DriveNo))
                        CSTMList = await CSTMList.Where(x => x.DriveNo == vm.DriveNo).ToListAsync();

                    //通訊地址
                    if (!string.IsNullOrEmpty(vm.Compaddr))
                        CSTMList = await CSTMList.Where(x => x.Compaddr.Contains(vm.Compaddr)).ToListAsync();

                    //稅別
                    if (!string.IsNullOrEmpty(vm.TaxType))
                        CSTMList = await CSTMList.Where(x => x.TaxType == vm.TaxType).ToListAsync();

                    //稅率
                    if (vm.Taxrate != null)
                        CSTMList = await CSTMList.Where(x => x.Taxrate == vm.Taxrate).ToListAsync();

                    //倉庫地址
                    if (!string.IsNullOrEmpty(vm.Sendaddr))
                        CSTMList = await CSTMList.Where(x => x.Sendaddr.Contains(vm.Sendaddr)).ToListAsync();

                    //區域類別
                    if (!string.IsNullOrEmpty(vm.AreaNo))
                        CSTMList = await CSTMList.Where(x => x.AreaNo == vm.AreaNo).ToListAsync();

                    //營業項目
                    if (!string.IsNullOrEmpty(vm.Product))
                        CSTMList = await CSTMList.Where(x => x.Product.Contains(vm.Product)).ToListAsync();

                    //單價列印
                    if (!string.IsNullOrEmpty(vm.PrintPrice))
                        CSTMList = await CSTMList.Where(x => x.PrintPrice == vm.PrintPrice).ToListAsync();

                    //售價類別
                    if (!string.IsNullOrEmpty(vm.PriceType))
                        CSTMList = await CSTMList.Where(x => x.PriceType == vm.PriceType).ToListAsync();

                    //現金扣%
                    if (vm.Discount != null)
                        CSTMList = await CSTMList.Where(x => x.Discount == vm.Discount).ToListAsync();

                    //計價幣別
                    if (!string.IsNullOrEmpty(vm.Ntus))
                        CSTMList = await CSTMList.Where(x => x.Ntus == vm.Ntus).ToListAsync();

                    //付款帳號
                    if (!string.IsNullOrEmpty(vm.Payaccount))
                        CSTMList = await CSTMList.Where(x => x.Payaccount.Contains(vm.Payaccount)).ToListAsync();

                    //付款銀行
                    if (!string.IsNullOrEmpty(vm.Paybank))
                        CSTMList = await CSTMList.Where(x => x.Paybank == vm.Paybank).ToListAsync();

                    //付款方式
                    if (!string.IsNullOrEmpty(vm.Payment))
                        CSTMList = await CSTMList.Where(x => x.Payment.Contains(vm.Payment)).ToListAsync();

                    //電子郵件
                    if (!string.IsNullOrEmpty(vm.Email))
                        CSTMList = await CSTMList.Where(x => x.Email.Contains(vm.Email)).ToListAsync();

                    //票期天數
                    if (vm.ChehkDay != null)
                        CSTMList = await CSTMList.Where(x => x.ChehkDay == vm.ChehkDay).ToListAsync();

                    //網址
                    if (!string.IsNullOrEmpty(vm.Www))
                        CSTMList = await CSTMList.Where(x => x.Www.Contains(vm.Www)).ToListAsync();

                    //備註
                    if (!string.IsNullOrEmpty(vm.Memo))
                        CSTMList = await CSTMList.Where(x => x.Memo.Contains(vm.Memo)).ToListAsync();
                }

                vm.customerList = await CSTMList.Select(x => new CSTMList
                {
                    CoName = x.Coname,
                    CoNo = x.CoNo
                }).ToListAsync();

                return View(vm);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Add()
        {
            var vm = new CustomerFormVM();
            await InitDropdownList(vm);
            return View(vm);
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(CustomerFormVM vm)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _service.AddAsync(vm.Cstm10);
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    HandleException(ex);
                }
            }

            await InitDropdownList(vm);
            return View(vm);
        }

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="coNo"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string coNo)
        {
            var vm = new CustomerFormVM()
            {
                Cstm10 = await _service.GetCustomerByIdAsync(coNo),
                IsEditMode = true
            };

            await InitDropdownList(vm);

            return View(vm);
        }

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CustomerFormVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _service.UpdateAsync(vm.Cstm10);
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }

            await InitDropdownList(vm);
            return View(vm);

        }

        /// <summary>
        /// 取得客戶下拉選單
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> GetCustomerList()
        {
            var customers = await _service.GetCustomersAsync();
            var cusList = await customers.Select(x => new { id = x.CoNo, text = x.CoNo + " " + x.Coname }).ToListAsync();
            return Json(cusList);
        }

        public async Task<IActionResult> GetCusDetail(string id)
        {
            try
            {
                var cus = await _service.GetCustomerByIdAsync(id);

                if (cus != null)
                    return Json(cus);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return NotFound();
        }

        /// <summary>
        /// 刪除
        /// </summary>
        /// <param name="CustomerId">客戶代碼</param>
        /// <returns></returns>
        public async Task<IActionResult> Delete(string CustomerId)
        {
            try
            {
                if (string.IsNullOrEmpty(CustomerId))
                {
                    return NotFound();
                }

                var deleteData = await _context.Cstm10
                    .Where(x => x.CoNo == CustomerId).FirstOrDefaultAsync();

                if (deleteData != null)
                {
                    _context.Cstm10.Remove(deleteData);
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction("Index");
            }
            catch (Exception)
            {

                throw;
            }
        }

        private async Task InitDropdownList(CustomerFormVM vm)
        {
            vm.SalesList = await _service.GetSalesListAsync();
            vm.DriverList = await _service.GetDriveListAsync();
            vm.AreaList = await _service.GetAreaListAsync();
            vm.PriceTypeList = await _service.GetPriceTypeListAsync();
        }

        private void HandleException(Exception ex)
        {
            var innerExceptionMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;

            if (innerExceptionMessage != null && innerExceptionMessage.Contains(PrimaryKeyConstraintErrorMessage))
            {
                ModelState.AddModelError("Cstm10.CoNo", DuplicateCustomerNumberErrorMessage);
            }
            else
            {
                ModelState.AddModelError("", ex.Message);
            }
        }

        /// <summary>
        /// 匯出
        /// </summary>
        /// <param name="vendorNo"></param>
        /// <returns></returns>
        public async Task<IActionResult> Export(string StartCoNo, string EndCoNo)
        {
            try
            {
                #region SelectList

                //清單資料
                var customerList = from cstm10 in _context.Cstm10
                                   select new
                                   {
                                       CoNo = cstm10.CoNo,
                                       Coname = cstm10.CoNo + string.Empty + cstm10.Coname
                                   };

                //清單
                ViewBag.CustomerList = new SelectList(customerList.ToList(), "CoNo", "Coname", string.Empty);

                #endregion

                var customerListData = await _context.Cstm10.Select(x => new CustomerList
                {
                    CoNo = x.CoNo,
                    Coname = x.Coname,
                    Uniform = x.Uniform,
                    Fax = x.Fax,
                    Boss = x.Boss,
                    Sales = x.Sales,
                    Tel1 = x.Tel1,
                    Tel2 = x.Tel2,
                    Compaddr = x.Compaddr,
                    Sendaddr = x.Sendaddr,
                }).ToListAsync();

                if (customerListData == null)
                {
                    return View(new CustomerExportVM());
                }

                //第一筆
                var firstData = _context.Cstm10.OrderBy(x => x.CoNo).First().CoNo;

                //最後一筆
                var lastData = _context.Cstm10.OrderByDescending(x => x.CoNo).First().CoNo;

                if (string.IsNullOrEmpty(StartCoNo) && string.IsNullOrEmpty(EndCoNo))
                {
                    customerListData = await customerListData
                        .Where(x => x.CoNo.CompareTo(firstData) >= 0 && x.CoNo.CompareTo(lastData) <= 0).ToListAsync();
                }
                else if (string.IsNullOrEmpty(StartCoNo))
                {
                    customerListData = await customerListData
                        .Where(x => x.CoNo.CompareTo(firstData) >= 0 && x.CoNo.CompareTo(EndCoNo) <= 0).ToListAsync();
                }
                else if (string.IsNullOrEmpty(EndCoNo))
                {
                    customerListData = await customerListData
                        .Where(x => x.CoNo.CompareTo(StartCoNo) >= 0 && x.CoNo.CompareTo(lastData) <= 0).ToListAsync();
                }
                else
                {
                    customerListData = await customerListData
                        .Where(x => x.CoNo.CompareTo(StartCoNo) >= 0 && x.CoNo.CompareTo(EndCoNo) <= 0).ToListAsync();
                }

                CustomerExportVM vm = new CustomerExportVM();

                vm.customerList = customerListData;

                return View(vm);
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// 匯出
        /// </summary>
        /// <param name="vendorNo"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Export(CustomerExportVM vm)
        {
            //var vendorListData = await _context.Vendor10.Select(x => new VendorList
            //{
            //    VendorNo = x.VendorNo,
            //    Vename = x.Vename,
            //    Uniform = x.Uniform,
            //    Fax = x.Fax,
            //    Boss = x.Boss,
            //    Sales = x.Sales,
            //    Tel1 = x.Tel1,
            //    Tel2 = x.Tel2,
            //    Invoaddr = x.Invoaddr,
            //    Factaddr = x.Factaddr,
            //}).ToListAsync();

            ////第一筆
            //var firstData = _context.Vendor10.OrderBy(x => x.VendorNo).First().VendorNo;

            ////最後一筆
            //var lastData = _context.Vendor10.OrderByDescending(x => x.VendorNo).First().VendorNo;

            //if (vendorListData == null)
            //{
            //    return View(new VendorExportViewModel());
            //}

            //if (string.IsNullOrEmpty(vm.StartVendorNo) && string.IsNullOrEmpty(vm.EndVendorNo))
            //{
            //    vendorListData = await vendorListData
            //        .Where(x => x.VendorNo.CompareTo(firstData) >= 0 && x.VendorNo.CompareTo(lastData) <= 0).ToListAsync();
            //}
            //else if (string.IsNullOrEmpty(vm.StartVendorNo))
            //{
            //    vendorListData = await vendorListData
            //        .Where(x => x.VendorNo.CompareTo(firstData) >= 0 && x.VendorNo.CompareTo(vm.EndVendorNo) <= 0).ToListAsync();
            //}
            //else if (string.IsNullOrEmpty(vm.EndVendorNo))
            //{
            //    vendorListData = await vendorListData
            //        .Where(x => x.VendorNo.CompareTo(vm.StartVendorNo) >= 0 && x.VendorNo.CompareTo(lastData) <= 0).ToListAsync();
            //}
            //else
            //{
            //    vendorListData = await vendorListData
            //        .Where(x => x.VendorNo.CompareTo(vm.StartVendorNo) >= 0 && x.VendorNo.CompareTo(vm.EndVendorNo) <= 0).ToListAsync();
            //}

            //vm.vendorList = vendorListData;

            ////建立Excel
            //HSSFWorkbook hssfworkbook = new HSSFWorkbook(); //建立活頁簿
            //ISheet sheet = hssfworkbook.CreateSheet("sheet"); //建立sheet

            ////新增標題列
            //sheet.CreateRow(0); //需先用CreateRow建立,才可通过GetRow取得該欄位
            //sheet.GetRow(0).CreateCell(0).SetCellValue("廠商編號");
            //sheet.GetRow(0).CreateCell(1).SetCellValue("廠商簡稱");
            //sheet.GetRow(0).CreateCell(2).SetCellValue("統一編號");
            //sheet.GetRow(0).CreateCell(3).SetCellValue("傳真");
            //sheet.GetRow(0).CreateCell(4).SetCellValue("負責人");
            //sheet.GetRow(0).CreateCell(5).SetCellValue("電話一");
            //sheet.GetRow(0).CreateCell(6).SetCellValue("電話二");
            //sheet.GetRow(0).CreateCell(7).SetCellValue("通訊地址一");
            //sheet.GetRow(0).CreateCell(8).SetCellValue("倉庫地址");

            ////填入資料
            //int rowIndex = 1;
            //for (int row = 0; row < vendorListData.Count(); row++)
            //{
            //    sheet.CreateRow(rowIndex).CreateCell(0).SetCellValue(vendorListData[row].VendorNo);
            //    sheet.GetRow(rowIndex).CreateCell(1).SetCellValue(vendorListData[row].Vename);
            //    sheet.GetRow(rowIndex).CreateCell(2).SetCellValue(vendorListData[row].Uniform);
            //    sheet.GetRow(rowIndex).CreateCell(3).SetCellValue(vendorListData[row].Fax);
            //    sheet.GetRow(rowIndex).CreateCell(4).SetCellValue(vendorListData[row].Boss);
            //    sheet.GetRow(rowIndex).CreateCell(5).SetCellValue(vendorListData[row].Tel1);
            //    sheet.GetRow(rowIndex).CreateCell(6).SetCellValue(vendorListData[row].Tel2);
            //    sheet.GetRow(rowIndex).CreateCell(7).SetCellValue(vendorListData[row].Invoaddr);
            //    sheet.GetRow(rowIndex).CreateCell(8).SetCellValue(vendorListData[row].Factaddr);

            //    rowIndex++;
            //}

            //var excelDatas = new MemoryStream();
            //hssfworkbook.Write(excelDatas);

            //return File(excelDatas.ToArray(), "application/vnd.ms-excel", string.Format($"廠商通訊錄.xls"));
            return View();
        }

        //[HttpPost]
        //public async Task<string> ChangeCoNo(string CoNo, string NewCoNo)
        //{
        //    if (!String.IsNullOrEmpty(CoNo) && !String.IsNullOrEmpty(NewCoNo))
        //    {
        //        var NewCustomer = await _context.Cstm10.Where(x => x.CoNo == NewCoNo).AnyAsync();

        //        if (NewCustomer) { return "客戶編號已存在、請重新輸入"; }

        //        var Customer = await _context.Cstm10.FindAsync(CoNo);

        //        if (Customer == null) { return "找無資料"; }

        //        try
        //        {
        //            Customer.CoNo = NewCoNo;

        //            _context.Cstm10.Add(Customer);
        //            await _context.SaveChangesAsync();

        //            Customer = await _context.Cstm10.FindAsync(CoNo);

        //            _context.Cstm10.Remove(Customer);
        //            await _context.SaveChangesAsync();


        //            return "success";
        //        }
        //        catch (Exception)
        //        {
        //            return "發生錯誤";
        //        }
        //    }

        //    return "資料不足";
        //}

        //#region 區域管理

        //public async Task<IActionResult> Area(string AreaNo)
        //{
        //    try
        //    {
        //        #region SelectList

        //        var areaListData = from stoArea in _context.STO_AREA
        //                           select new
        //                           {
        //                               AreaId = stoArea.AREA_ID,
        //                               AreaName = stoArea.AREA_ID + string.Empty + stoArea.AREA_NAME,
        //                           };

        //        ViewBag.AreaList = new SelectList(areaListData.ToList(), "AreaId", "AreaName", string.Empty);

        //        #endregion

        //        //找出區域資料
        //        var areaData = await _context.STO_AREA.Select(x => new AreaList
        //        {
        //            AREA_ID = x.AREA_ID,
        //            AREA_NAME = x.AREA_NAME,
        //            AREA_ORDER = x.AREA_ORDER
        //        }).ToListAsync();

        //        AreaIndexViewModel vm = new AreaIndexViewModel();

        //        if (!string.IsNullOrEmpty(AreaNo))
        //        {
        //            areaData = await areaData.Where(x => x.AREA_NAME.Contains(AreaNo)).ToListAsync();
        //        }
        //        vm.areaLst = await areaData.OrderBy(x => x.AREA_ORDER).ToListAsync();

        //        return View(vm);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        //public async Task<IActionResult> AreaEdit(string AreaNo, string AreaName)
        //{
        //    try
        //    {
        //        var intAreaNo = 0;

        //        if (string.IsNullOrEmpty(AreaNo))
        //        {
        //            return NotFound();
        //        }

        //        intAreaNo = int.Parse(AreaNo);

        //        var areaEditData = await _context.STO_AREA.Where(x => x.AREA_ID == intAreaNo).FirstOrDefaultAsync();

        //        if (areaEditData != null)
        //        {
        //            areaEditData.AREA_NAME = AreaName;
        //            areaEditData.AREA_TIME = DateTime.Now;
        //            areaEditData.AREA_CODE = DateTime.Now.ToString("yyyyMMddhhmmss");
        //        }

        //        _context.STO_AREA.Update(areaEditData);
        //        await _context.SaveChangesAsync();

        //        return Json(1);
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        //public async Task<IActionResult> AreaAdd(string AddAreaName)
        //{
        //    try
        //    {
        //        var insertData = new STO_AREA
        //        {
        //            AREA_NAME = AddAreaName,
        //            AREA_TIME = DateTime.Now,
        //            AREA_CODE = DateTime.Now.ToString("yyyyMMddhhmmss"),
        //            AREA_ORDER = 0,
        //            AREA_STATE = 1,
        //        };

        //        _context.STO_AREA.Add(insertData);
        //        await _context.SaveChangesAsync();

        //        return Json(1);
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        //public async Task<IActionResult> DelArea(string AreaNo)
        //{
        //    try
        //    {
        //        var intAreaNo = 0;

        //        if (string.IsNullOrEmpty(AreaNo))
        //        {
        //            return NotFound();
        //        }

        //        intAreaNo = int.Parse(AreaNo);

        //        var delData = await _context.STO_AREA.Where(x => x.AREA_ID == intAreaNo).FirstOrDefaultAsync();

        //        _context.STO_AREA.Remove(delData);
        //        await _context.SaveChangesAsync();

        //        return Json(1);
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        //public async Task<IActionResult> OrderArea(string[] AreaNos)
        //{
        //    try
        //    {
        //        for (var i = 0; i < AreaNos.Length; i++)
        //        {
        //            var areano = Convert.ToInt32(AreaNos[i]);
        //            var data = _context.STO_AREA.Where(x => x.AREA_ID == areano).FirstOrDefault();
        //            data.AREA_ORDER = i + 1;
        //        }

        //        await _context.SaveChangesAsync();

        //        return Json(1);
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}

        //#endregion 區域管理

        //#region 子公司

        //public async Task<IActionResult> AddNewItem(CustomerIndexViewModel vm)
        //{
        //    try
        //    {
        //        //檢查是否有母公司編號
        //        if (string.IsNullOrEmpty(vm.OldCoNo))
        //        {
        //            return Json(0);
        //        }

        //        //檢查子公司編號是否重複
        //        var checkData = _context.Cstm10.Where(x => x.CoNo == vm.NewItemCoNo).Any();

        //        if (checkData)
        //        {
        //            return Json(0);
        //        }

        //        var insertData = new Cstm10
        //        {
        //            CoNo = vm.NewItemCoNo,
        //            Uniform = vm.NewItemUniform,
        //            CusType = vm.NewItemCusType,
        //            Company = vm.NewItemCompany,
        //            Coname = vm.NewItemConame,
        //            Invocomp = vm.NewItemInvocomp,
        //            Dlien = vm.NewItemDlien,
        //            Tel1 = vm.NewItemTel1,
        //            Boss = vm.NewItemBoss,
        //            Fax = vm.NewItemFax,
        //            PeNo = vm.NewItemPeNo,
        //            Tel2 = vm.NewItemTel2,
        //            Sales = vm.NewItemSales,
        //            Mobile = vm.NewItemMobile,
        //            DriveNo = vm.NewItemDriveNo,
        //            Compaddr = vm.NewItemCompaddr,
        //            TaxType = vm.NewItemTaxType,
        //            Taxrate = vm.NewItemTaxrate,
        //            Sendaddr = vm.NewItemSendaddr,
        //            AreaNo = vm.NewItemAreaNo,
        //            Product = vm.NewItemProduct,
        //            PrintPrice = vm.NewItemPrintPrice,
        //            PriceType = vm.NewItemPriceType,
        //            Discount = vm.NewItemDiscount,
        //            Ntus = vm.NewItemNtus,

        //            Payaccount = vm.NewItemPayaccount,
        //            Paybank = vm.NewItemPaybank,
        //            Email = vm.NewItemEmail,
        //            Www = vm.NewItemWww,
        //            Memo = vm.NewItemMemo,
        //            ParentId = vm.OldCoNo,
        //        };

        //        _context.Cstm10.Add(insertData);
        //        await _context.SaveChangesAsync();

        //        return Json(1);
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        //#endregion 子公司
    }
}
