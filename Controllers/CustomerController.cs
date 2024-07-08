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
using Newtonsoft.Json;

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
        /// 首頁
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Index(CustomerVM vm,bool isEdit=false)
        {
            if (!isEdit)
            {
                TempData["SearchCriteria"] = JsonConvert.SerializeObject(vm.Cstm10);
            }
            else
            {
                var savedCriteria = TempData["SearchCriteria"] as string;

                if (!string.IsNullOrEmpty(savedCriteria))
                    vm.Cstm10 = JsonConvert.DeserializeObject<Cstm10>(savedCriteria);
            }
            vm.CusList = await _service.SearchAsync(vm.Cstm10);

            await PrepareVM(vm);
            vm.IsAddOrEditMode = false;
            return View(vm);
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Add()
        {
            var vm = new CustomerVM()
            {
                IsAddOrEditMode = true
            };
            await PrepareVM(vm);
            return View(vm);
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(CustomerVM vm)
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
            else
            {
                foreach (var modelState in ModelState.Values)
                {
                    foreach (var error in modelState.Errors)
                    {
                        System.Diagnostics.Debug.WriteLine(error.ErrorMessage);
                    }
                }
            }
            await PrepareVM(vm);
            return View(vm);
        }

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="coNo"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string coNo)
        {
            var vm = new CustomerVM()
            {
                Cstm10 = await _service.GetCustomerByIdAsync(coNo),
                IsAddOrEditMode=true
            };

            await PrepareVM(vm);

            return View(vm);
        }

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CustomerVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _service.UpdateAsync(vm.Cstm10);
                    var savedCriteria = TempData["SearchCriteria"] as string;

                    if (!string.IsNullOrEmpty(savedCriteria))
                    {
                        var searchCriteria = JsonConvert.DeserializeObject<Cstm10>(savedCriteria);
                        TempData["SearchCriteria"] = savedCriteria;
                        return RedirectToAction("Index", new { isEdit=true });
                    }
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
            await PrepareVM(vm);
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

        private async Task PrepareVM(CustomerVM vm)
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

        public async Task<IActionResult> Area(string AreaNo)
        {
            try
            {
                #region SelectList

                var areaListData = from stoArea in _context.STO_AREA
                                   select new
                                   {
                                       AreaId = stoArea.AREA_ID,
                                       AreaName = stoArea.AREA_ID + string.Empty + stoArea.AREA_NAME,
                                   };

                ViewBag.AreaList = new SelectList(areaListData.ToList(), "AreaId", "AreaName", string.Empty);

                #endregion

                //找出區域資料
                var areaData = await _context.STO_AREA.Select(x => new AreaList
                {
                    AREA_ID = x.AREA_ID,
                    AREA_NAME = x.AREA_NAME,
                    AREA_ORDER = x.AREA_ORDER
                }).ToListAsync();

                AreaIndexViewModel vm = new AreaIndexViewModel();

                if (!string.IsNullOrEmpty(AreaNo))
                {
                    areaData = await areaData.Where(x => x.AREA_NAME.Contains(AreaNo)).ToListAsync();
                }
                vm.areaLst = await areaData.OrderBy(x => x.AREA_ORDER).ToListAsync();

                return View(vm);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IActionResult> AreaEdit(string AreaNo, string AreaName)
        {
            try
            {
                var intAreaNo = 0;

                if (string.IsNullOrEmpty(AreaNo))
                {
                    return NotFound();
                }

                intAreaNo = int.Parse(AreaNo);

                var areaEditData = await _context.STO_AREA.Where(x => x.AREA_ID == intAreaNo).FirstOrDefaultAsync();

                if (areaEditData != null)
                {
                    areaEditData.AREA_NAME = AreaName;
                    areaEditData.AREA_TIME = DateTime.Now;
                    areaEditData.AREA_CODE = DateTime.Now.ToString("yyyyMMddhhmmss");
                }

                _context.STO_AREA.Update(areaEditData);
                await _context.SaveChangesAsync();

                return Json(1);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<IActionResult> AreaAdd(string AddAreaName)
        {
            try
            {
                var insertData = new STO_AREA
                {
                    AREA_NAME = AddAreaName,
                    AREA_TIME = DateTime.Now,
                    AREA_CODE = DateTime.Now.ToString("yyyyMMddhhmmss"),
                    AREA_ORDER = 0,
                    AREA_STATE = 1,
                };

                _context.STO_AREA.Add(insertData);
                await _context.SaveChangesAsync();

                return Json(1);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<IActionResult> DelArea(string AreaNo)
        {
            try
            {
                var intAreaNo = 0;

                if (string.IsNullOrEmpty(AreaNo))
                {
                    return NotFound();
                }

                intAreaNo = int.Parse(AreaNo);

                var delData = await _context.STO_AREA.Where(x => x.AREA_ID == intAreaNo).FirstOrDefaultAsync();

                _context.STO_AREA.Remove(delData);
                await _context.SaveChangesAsync();

                return Json(1);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<IActionResult> OrderArea(string[] AreaNos)
        {
            try
            {
                for (var i = 0; i < AreaNos.Length; i++)
                {
                    var areano = Convert.ToInt32(AreaNos[i]);
                    var data = _context.STO_AREA.Where(x => x.AREA_ID == areano).FirstOrDefault();
                    data.AREA_ORDER = i + 1;
                }

                await _context.SaveChangesAsync();

                return Json(1);
            }
            catch
            {
                throw;
            }
        }
    }
}
