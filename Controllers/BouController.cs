using ERP6.Models;
using ERP6.Repositories.Bou10;
using ERP6.Repositories.Bou20;
using ERP6.Repositories.Customer;
using ERP6.Repositories.Stock10;
using ERP6.Repositories.USERS;
using ERP6.ViewModels.Bou;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Controllers
{
    // 報價單
    public class BouController : Controller
    {
        private readonly IBou10Rep _bou10Rep;
        private readonly IBou20Rep _bou20Rep;
        private readonly ICustomerRep _cusRep;
        private readonly IStock10Rep _stock10Rep;
        private readonly IUserRep _userRep;

        public BouController(IBou10Rep bou10Rep, IBou20Rep bou20Rep, ICustomerRep cusRep, IStock10Rep stock10Rep, IUserRep userRep)
        {
            _bou10Rep = bou10Rep;
            _bou20Rep = bou20Rep;
            _cusRep = cusRep;
            _stock10Rep = stock10Rep;
            _userRep = userRep;
        }

        // 列表
        public async Task<IActionResult> Index(IndexViewModel filter = null)
        {
            var vm = new IndexViewModel()
            {
                List = await _bou10Rep.GetList(filter.Bou10),
            };

            ViewBag.Type = "Index";

            return View(vm);
        }

        // 詳細
        public async Task<IActionResult> Detail(string bouNo)
        {
            var bou10 = await _bou10Rep.GetByIdAsync(bouNo);
            var cus = await _cusRep.GetByIdAsync(bou10.CoNo);
            var cusType = cus.PriceType;

            var bou20s = await _bou20Rep.GetByBouNoAsync(bouNo, cusType);
            bou20s.Reverse();

            var result = new
            {
                MainData = await _bou10Rep.GetByIdAsync(bouNo),
                Items = bou20s,
            };

            return Json(result);
        }

        // 新增
        public IActionResult Add()
        {
            var vm = new FormVM()
            {
                Bou10 = new Bou10()
                {
                    Userid = HttpContext.Session.GetString("UserAc")
                }
            };
            return View(vm);
        }

        // 新增
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(FormVM model)
        {
            ValidateData(model);

            if (!ModelState.IsValid)
                return View(model);

            var quNo = await _bou10Rep.GetQuNoAsync();

            var transaction = await _bou10Rep.BeginTransactionAsync();

            try
            {
                // 新增主表
                var bou10 = new Bou10();
                bou10 = model.Bou10;
                bou10.QuNo = quNo;
                bou10.QuDate = model.Bou10.QuDate.Replace("-", "");
                bou10.SendDate = model.Bou10.SendDate.Replace("-", "");

                await _bou10Rep.AddAsync(bou10);

                // 新增明細
                var bou20List = new List<Bou20>();

                foreach (var item in model.Bou20List)
                {
                    var bou20 = new Bou20()
                    {
                        QuNo = quNo,
                        Serno = item.Serno,
                        PartNo = item.PartNo,
                        Spec = item.Spec,
                        Qty = item.Qty,
                        Unit = item.Unit,
                        Price = item.Price,
                        Discount = item.Discount,
                        Amount = item.Amount,
                        Memo = item.Memo,
                        SPrice = item.SPrice,
                        Profit = item.Profit,
                    };
                    bou20List.Add(bou20);
                }

                _bou20Rep.AddRange(bou20List);

                await _bou10Rep.SaveAsync();
                await transaction.CommitAsync();

                return RedirectToAction("Index");
            }
            catch (Exception e)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", e.Message);
                return View(model);
            }
        }

        // 修改
        public async Task<IActionResult> Edit(string quNo, string cusType)
        {
            var vm = new FormVM
            {
                Bou10 = await _bou10Rep.GetByIdAsync(quNo),
                Bou20List = await _bou20Rep.GetByBouNoAsync(quNo, cusType)
            };

            if (!string.IsNullOrEmpty(vm.Bou10.QuDate))
            {
                vm.Bou10.QuDate = DateTime.ParseExact(vm.Bou10.QuDate, "yyyyMMdd", null).ToString("yyyy-MM-dd");
            }
            if (!string.IsNullOrEmpty(vm.Bou10.SendDate))
            {
                vm.Bou10.SendDate = DateTime.ParseExact(vm.Bou10.SendDate, "yyyyMMdd", null).ToString("yyyy-MM-dd");
            }

            return View(vm);
        }

        // 修改
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(FormVM model)
        {
            ValidateData(model);

            if (!ModelState.IsValid)
                return View(model);

            var transaction = await _bou10Rep.BeginTransactionAsync();

            try
            {
                // 更新主表
                var bou10 = await _bou10Rep.GetByIdAsync(model.Bou10.QuNo);

                if (bou10 == null)
                {
                    ModelState.AddModelError("", "找不到報價單主表資料。");
                    await transaction.RollbackAsync();
                    return View(model);
                }

                bou10.QuDate = model.Bou10.QuDate.Replace("-", "");
                bou10.SendDate = model.Bou10.SendDate.Replace("-", "");
                bou10.CoNo = model.Bou10.CoNo;
                bou10.Corp = model.Bou10.Corp;
                bou10.Fax = model.Bou10.Fax;
                bou10.Atte = model.Bou10.Atte;
                bou10.Tel = model.Bou10.Tel;
                bou10.SendAddr = model.Bou10.SendAddr;
                bou10.Payment = model.Bou10.Payment;
                bou10.Memo = model.Bou10.Memo;
                bou10.Sales = model.Bou10.Sales;
                bou10.Ntus = model.Bou10.Ntus;
                bou10.Total = model.Bou10.Total;
                bou10.Userid = model.Bou10.Userid;
                bou10.PaperTail = model.Bou10.PaperTail;
                bou10.Total1 = model.Bou10.Total1;
                bou10.Total0 = model.Bou10.Total0;
                bou10.YnPass = model.Bou10.YnPass;

                _bou10Rep.Update(bou10);

                // 刪除舊明細
                var existingBou20List = await _bou20Rep.GetEntitiesByBouNoAsync(model.Bou10.QuNo);
                _bou20Rep.RemoveRange(existingBou20List);

                // 新增新明細
                var bou20List = new List<Bou20>();
                foreach (var item in model.Bou20List)
                {
                    var bou20 = new Bou20()
                    {
                        QuNo = model.Bou10.QuNo,
                        Serno = item.Serno,
                        PartNo = item.PartNo,
                        Spec = item.Spec,
                        Qty = item.Qty,
                        Unit = item.Unit,
                        Price = item.Price,
                        Discount = item.Discount,
                        Amount = item.Amount,
                        Memo = item.Memo,
                        SPrice = item.SPrice,
                        Profit = item.Profit,
                    };
                    bou20List.Add(bou20);
                }

                _bou20Rep.AddRange(bou20List);

                await _bou10Rep.SaveAsync();
                await transaction.CommitAsync();

                return RedirectToAction("Index");
            }
            catch (Exception e)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", e.Message);
                return View(model);
            }
        }

        // 刪除
        public async Task<IActionResult> Delete(string quNo)
        {
            var transaction = await _bou10Rep.BeginTransactionAsync();
            try
            {
                var bou10 = await _bou10Rep.GetByIdAsync(quNo);
                if (bou10 == null)
                {
                    await transaction.RollbackAsync();
                    return NotFound($"報價單號 {quNo} 不存在。");
                }
                _bou10Rep.Delete(bou10);

                var bou20s = await _bou20Rep.GetEntitiesByBouNoAsync(quNo);
                if (bou20s != null && bou20s.Any())
                {
                    _bou20Rep.RemoveRange(bou20s);
                }

                await _bou10Rep.SaveAsync();
                await transaction.CommitAsync();
                return Ok(); // 成功時返回 200 OK
            }
            catch (Exception e)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, e.Message); // 失敗時返回 500 和錯誤訊息
            }
        }

        // 取得客戶資訊
        public async Task<IActionResult> GetCustomerInfo(string coNo)
        {
            var data = await _cusRep.GetByIdAsync(coNo);
            return Json(data);
        }

        // 取得商品
        public async Task<IActionResult> GetProducts(string cusId)
        {
            var data = await _stock10Rep.GetAllAsync();
            var cus = await _cusRep.GetByIdAsync(cusId);
            var cusType = cus.PriceType;
            var result = data.Select(x => new
            {
                id = x.PartNo,
                text = $"{x.PartNo} {x.Spec}",
                data = x,
                pPrice = cusType switch
                {
                    "批發價" => (decimal)(x.Price1 ?? 0.0),
                    "門市價" => (decimal)(x.Price2 ?? 0.0),
                    "公教價" => (decimal)(x.Price3 ?? 0.0),
                    _ => 0.0m // 預設價格，如果沒有匹配的客戶類型
                }
            });

            return Json(result);
        }

        // 取得所有商品類型
        public async Task<IActionResult> GetAllProductType()
        {
            var data = await _stock10Rep.GetAllProductTypeAsync();
            return Json(data);
        }

        // 根據產品類型陣列取得產品清單
        public async Task<IActionResult> GetProductsByTypes([FromBody] List<string> productTypes)
        {
            if (productTypes == null || productTypes.Count == 0)
            {
                return Json(new List<string>());
            }

            var data = await _stock10Rep.GetProductsByTypesAsync(productTypes);
            return Json(data.Select(x => x.PartNo));
        }

        // 驗證資料
        private void ValidateData(FormVM vm)
        {
            if (string.IsNullOrEmpty(vm.Bou10.QuDate))
            {
                ModelState.AddModelError("Bou10.QuDate", "報價日期不能為空");
            }
            if (string.IsNullOrEmpty(vm.Bou10.CoNo))
            {
                ModelState.AddModelError("Bou10.CoNo", "客戶編號不能為空");
            }
            if (string.IsNullOrEmpty(vm.Bou10.Sales))
            {
                ModelState.AddModelError("Bou10.Sales", "業務人員不能為空");
            }
            if (vm.Bou20List == null || vm.Bou20List.Count == 0)
            {
                ModelState.AddModelError("Bou20List", "明細不能為空");
            }
        }
    }
}
