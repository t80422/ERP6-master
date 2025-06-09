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
            var bou20s = await _bou20Rep.GetByBouNoAsync(bouNo);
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
        public async Task<IActionResult> Edit(string quNo)
        {
            var vm = new FormVM
            {
                Bou10 = await _bou10Rep.GetByIdAsync(quNo),
                Bou20List = await _bou20Rep.GetByBouNoAsync(quNo)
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
        public async Task<IActionResult> GetProducts()
        {
            var data = await _stock10Rep.GetAllAsync();
            var result = data.Select(x => new
            {
                id = x.PartNo,
                text = $"{x.PartNo} {x.Spec}",
                data = x
            });

            return Json(result);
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


        //#region 主表

        //[Obsolete]
        ///// <summary>
        ///// 首頁
        ///// </summary>
        ///// <returns></returns>
        //public async Task<IActionResult> Index_ord(IndexViewModel vm)
        //{
        //    try
        //    {
        //        #region SelectList

        //        //付款方式清單資料
        //        ViewBag.PaymentList = new SelectList(_context.Phase20.Where(x => x.Whereuse == "付款方式").ToList(), "Phase", "Phase", string.Empty);

        //        #endregion SelectList

        //        if (!vm.IsSearch)
        //        {
        //            //如果有資料的話，帶出來
        //            if (!string.IsNullOrEmpty(vm.QuNo))
        //            {
        //                vm = await (from bou10 in _context.Bou10
        //                            where bou10.QuNo == vm.QuNo
        //                            select new IndexViewModel
        //                            {
        //                                QuNo = bou10.QuNo,
        //                                QuDate = !string.IsNullOrEmpty(bou10.QuDate) ?
        //                                    DateTime.ParseExact(bou10.QuDate, "yyyyMMdd", null).ToString("yyyy-MM-dd") : null,
        //                                CoNo = bou10.CoNo,
        //                                Corp = bou10.Corp,
        //                                Fax = bou10.Fax,
        //                                Atte = bou10.Atte,
        //                                Tel = bou10.Tel,
        //                                SendAddr = bou10.SendAddr,
        //                                Payment = bou10.Payment,
        //                                SendDate = !string.IsNullOrEmpty(bou10.SendDate) ?
        //                                    DateTime.ParseExact(bou10.SendDate, "yyyyMMdd", null).ToString("yyyy-MM-dd") : null,
        //                                Memo = bou10.Memo,
        //                                Sales = bou10.Sales,//業務人員
        //                                Ntus = bou10.Ntus,
        //                                Total = bou10.Total,
        //                                Userid = bou10.Userid,
        //                                PaperTail = bou10.PaperTail,
        //                                Total1 = bou10.Total1,
        //                                Total0 = bou10.Total0,
        //                                YnPass = bou10.YnPass,
        //                            }).FirstOrDefaultAsync();

        //                //確認資料
        //                var checkData = _context.Bou20.Where(x => x.QuNo == vm.QuNo).Any();

        //                //找出子表清單
        //                if (checkData)
        //                {
        //                    vm.bou20List = await (from bou20 in _context.Bou20
        //                                          join stock10 in _context.Stock10
        //                                          on bou20.PartNo equals stock10.PartNo
        //                                          where bou20.QuNo == vm.QuNo
        //                                          select new Bou20List
        //                                          {
        //                                              QuNo = bou20.QuNo,
        //                                              Serno = bou20.Serno,
        //                                              PartNo = bou20.PartNo,
        //                                              Spec = bou20.Spec,
        //                                              Qty = bou20.Qty,
        //                                              Unit = bou20.Unit,
        //                                              Price = bou20.Price,
        //                                              Amount = bou20.Amount,
        //                                              Discount = bou20.Discount,
        //                                              Memo = bou20.Memo,
        //                                              SPrice = bou20.SPrice,
        //                                              Profit = bou20.Profit,
        //                                              TaxType = stock10.TaxType,
        //                                          }).ToListAsync();
        //                }
        //            }
        //        }

        //        vm.bou10List = await (from bou10 in _context.Bou10
        //                              select new Bou10List
        //                              {
        //                                  QuNo = bou10.QuNo,
        //                                  QuDate = !string.IsNullOrEmpty(bou10.QuDate) ?
        //                                      DateTime.ParseExact(bou10.QuDate, "yyyyMMdd", null).ToString("yyyy-MM-dd") : null,
        //                                  CoNo = bou10.CoNo,
        //                                  Corp = bou10.Corp,
        //                                  Fax = bou10.Fax,
        //                                  Atte = bou10.Atte,
        //                                  Tel = bou10.Tel,
        //                                  SendAddr = bou10.SendAddr,
        //                                  Payment = bou10.Payment,
        //                                  SendDate = !string.IsNullOrEmpty(bou10.SendDate) ?
        //                                      DateTime.ParseExact(bou10.SendDate, "yyyyMMdd", null).ToString("yyyy-MM-dd") : null,
        //                                  Memo = bou10.Memo,
        //                                  Sales = bou10.Sales,//業務人員
        //                                  Ntus = bou10.Ntus,
        //                                  Total = bou10.Total,
        //                                  Userid = bou10.Userid,
        //                                  PaperTail = bou10.PaperTail,
        //                                  Total1 = bou10.Total1,
        //                                  Total0 = bou10.Total0,
        //                                  YnPass = bou10.YnPass,
        //                              }).ToListAsync();

        //        if (vm.IsSearch)
        //        {
        //            //報價日期
        //            if (!string.IsNullOrEmpty(vm.QuDate))
        //            {
        //                vm.QuDate = vm.QuDate.Replace("-", "");

        //                vm.bou10List = await vm.bou10List.Where(x => x.QuDate == vm.QuDate).ToListAsync();
        //            }

        //            //客戶編號
        //            if (!string.IsNullOrEmpty(vm.CoNo))
        //            {
        //                vm.bou10List = await vm.bou10List.Where(x => x.CoNo.Contains(vm.CoNo)).ToListAsync();
        //            }

        //            //報價單號
        //            if (!string.IsNullOrEmpty(vm.QuNo))
        //            {
        //                vm.bou10List = await vm.bou10List.Where(x => x.QuNo.Contains(vm.QuNo)).ToListAsync();
        //            }

        //            //公司名稱
        //            if (!string.IsNullOrEmpty(vm.Corp))
        //            {
        //                vm.bou10List = await vm.bou10List.Where(x => x.QuNo.Contains(vm.Corp)).ToListAsync();
        //            }

        //            //聯絡人
        //            if (!string.IsNullOrEmpty(vm.Atte))
        //            {
        //                vm.bou10List = await vm.bou10List.Where(x => x.Atte.Contains(vm.Atte)).ToListAsync();
        //            }

        //            //聯絡電話
        //            if (!string.IsNullOrEmpty(vm.Tel))
        //            {
        //                vm.bou10List = await vm.bou10List.Where(x => x.Tel.Contains(vm.Tel)).ToListAsync();
        //            }
        //        }

        //        return View(vm);
        //    }
        //    catch (Exception e)
        //    {
        //        throw;
        //    }
        //}

        //public async Task<IActionResult> Search(string QuNo)
        //{
        //    //先找出主表資料
        //    IndexViewModel vm = await (from bou10 in _context.Bou10
        //                               join pepo10 in _context.Pepo10
        //                               on bou10.Sales equals pepo10.PeNo into ps
        //                               from pepo10 in ps.DefaultIfEmpty()
        //                               where bou10.QuNo == QuNo
        //                               select new IndexViewModel
        //                               {
        //                                   QuNo = bou10.QuNo,
        //                                   QuDate = !string.IsNullOrEmpty(bou10.QuDate) ?
        //                                       DateTime.ParseExact(bou10.QuDate, "yyyyMMdd", null).ToString("yyyy-MM-dd") : null,
        //                                   CoNo = bou10.CoNo,
        //                                   Corp = bou10.Corp,
        //                                   Fax = bou10.Fax,
        //                                   Atte = bou10.Atte,
        //                                   Tel = bou10.Tel,
        //                                   SendAddr = bou10.SendAddr,
        //                                   Payment = bou10.Payment,
        //                                   SendDate = !string.IsNullOrEmpty(bou10.SendDate) ?
        //                                       DateTime.ParseExact(bou10.SendDate, "yyyyMMdd", null).ToString("yyyy-MM-dd") : null,
        //                                   Memo = bou10.Memo,
        //                                   Sales = bou10.Sales,//業務人員
        //                                   Ntus = bou10.Ntus,
        //                                   Total = bou10.Total,
        //                                   Userid = bou10.Userid,
        //                                   PaperTail = bou10.PaperTail,
        //                                   Total1 = bou10.Total1,
        //                                   Total0 = bou10.Total0,
        //                                   YnPass = bou10.YnPass,
        //                               }).FirstOrDefaultAsync();

        //    //子表列表資料
        //    var bou20List = await (from bou20 in _context.Bou20
        //                           join stock10 in _context.Stock10
        //                           on bou20.PartNo equals stock10.PartNo
        //                           where bou20.QuNo == QuNo
        //                           select new Bou20List
        //                           {
        //                               QuNo = bou20.QuNo,
        //                               Serno = bou20.Serno,
        //                               PartNo = bou20.PartNo,
        //                               Spec = bou20.Spec,
        //                               Qty = bou20.Qty,
        //                               Unit = bou20.Unit,
        //                               Price = bou20.Price,
        //                               Amount = bou20.Amount,
        //                               Discount = bou20.Discount,
        //                               Memo = bou20.Memo,
        //                               SPrice = bou20.SPrice,
        //                               Profit = bou20.Profit,
        //                               TaxType = stock10.TaxType,
        //                           }).ToListAsync();

        //    if (bou20List != null)
        //    {
        //        vm.bou20List = bou20List;
        //    }

        //    return Json(vm);
        //}

       

        //public async Task<IActionResult> SearchDetail(string PartNo, int SerNo)
        //{
        //    try
        //    {
        //        var data = await (from bou20 in _context.Bou20
        //                          join stock10 in _context.Stock10
        //                          on bou20.PartNo equals stock10.PartNo
        //                          where bou20.PartNo == PartNo && bou20.Serno == SerNo
        //                          select new
        //                          {
        //                              QuNo = bou20.QuNo,
        //                              Serno = bou20.Serno,
        //                              PartNo = bou20.PartNo,
        //                              Spec = bou20.Spec,
        //                              Qty = bou20.Qty,
        //                              Unit = bou20.Unit,
        //                              Price = bou20.Price,
        //                              Amount = bou20.Amount,
        //                              Discount = bou20.Discount,
        //                              Memo = bou20.Memo,
        //                              SPrice = bou20.SPrice,
        //                              Profit = bou20.Profit,
        //                              TaxType = stock10.TaxType,
        //                          }).FirstOrDefaultAsync();

        //        return Json(data);
        //    }
        //    catch (Exception e)
        //    {

        //        throw;
        //    }
        //}

       
    }
}
