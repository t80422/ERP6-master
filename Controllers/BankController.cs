using ERP6.Models;
using ERP6.ViewModels.Bank;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace ERP6.Controllers
{
    public class BankController : Controller
    {
        private readonly EEPEF01Context _context;

        public BankController(EEPEF01Context context)
        {
            _context = context;
        }

        /// <summary>
        /// 首頁
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Index(IndexViewModel vm)
        {
            try
            {
                if (!vm.IsSearch)
                {
                    //如果有資料的話，帶出來
                    if (!string.IsNullOrEmpty(vm.BankNo))
                    {
                        var oGetData = (from bank10 in _context.Bank10
                                        select new IndexViewModel
                                        {
                                            BankNo = bank10.BankNo,
                                            BankName = bank10.BankName,
                                            Initamount = bank10.Initamount,
                                            Accno = bank10.Accno,
                                            Initdate = bank10.Initdate,
                                            Ntus = bank10.Ntus,
                                        }).FirstOrDefault();
                    }
                }

                //取得資料
                var bank10List = await (from bank10 in _context.Bank10
                                        select new Bank10List
                                        {
                                            BankNo = bank10.BankNo,
                                            BankName = bank10.BankName,
                                            Initamount = bank10.Initamount,
                                            Accno = bank10.Accno,
                                            Initdate = bank10.Initdate,
                                            Ntus = bank10.Ntus,
                                        }).ToListAsync();

                //搜尋條件
                if (vm.IsSearch)
                {
                    //帳戶
                    if (!string.IsNullOrEmpty(vm.BankNo))
                    {
                        bank10List = await bank10List.Where(x => x.BankNo.Contains(vm.BankNo)).ToListAsync();
                    }

                    //初期日期
                    if (!string.IsNullOrEmpty(vm.Initdate))
                    {
                        vm.Initdate = vm.Initdate.Replace("-", "");

                        bank10List = await bank10List.Where(x => x.Initdate == vm.Initdate).ToListAsync();
                    }

                    //對應的會計科目
                    if (!string.IsNullOrEmpty(vm.AccnoDDL))
                    {
                        bank10List = await bank10List.Where(x => x.Accno == vm.AccnoDDL).ToListAsync();
                    }
                }

                vm.bank10List = bank10List;

                return View(vm);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 新增資料
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Add()
        {
            try
            {
                AddViewModel vm = new AddViewModel();

                //取得資料
                var bank10List = await (from bank10 in _context.Bank10
                                        select new Bank10List
                                        {
                                            BankNo = bank10.BankNo,
                                            BankName = bank10.BankName,
                                            Initamount = bank10.Initamount,
                                            Accno = bank10.Accno,
                                            Initdate = bank10.Initdate,
                                            Ntus = bank10.Ntus,
                                        }).ToListAsync();

                vm.bank10List = bank10List;

                return View(vm);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 新增資料
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(AddViewModel vm)
        {
            try
            {
                //檢查AccNo是否唯一
                var checkNo = _context.Bank10.Where(x => x.Accno == vm.Accno).FirstOrDefault();

                if (checkNo != null)
                {
                    vm.IsTrue = false;
                    vm.ErrorMessage = "資料已經存在，請重新編輯";

                    return Json(vm);
                }

                //新增所需資料(廠商)
                Bank10 insertData = new Bank10
                {
                    BankNo = vm.BankNo,
                    BankName = vm.BankName,
                    Initdate = string.IsNullOrEmpty(vm.Initdate) ? null : vm.Initdate.Replace("-", ""),
                    Initamount = vm.Initamount,
                    Accno = vm.Accno,
                    Ntus = vm.Ntus,
                };

                _context.Bank10.Add(insertData);
                await _context.SaveChangesAsync();

                vm.IsTrue = true;

                return Json(vm);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 編輯資料
        /// </summary>
        /// <param name="BankNo"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string BankNo)
        {
            EditViewModel vm = new EditViewModel();

            //會計科目清單資料
            var accNoListData = from accNo10 in _context.Accno10
                                select new
                                {
                                    AccNo = accNo10.Accno,
                                    AccName = accNo10.Accno + string.Empty + accNo10.Accname
                                };

            //會計科目清單
            ViewBag.AccNoListData = new SelectList(accNoListData.ToList(), "AccNo", "AccName", string.Empty);

            try
            {
                if (string.IsNullOrEmpty(BankNo))
                {
                    return NotFound();
                }


                //資料
                var bankData = _context.Bank10
                    .Where(x => x.BankNo == BankNo).FirstOrDefault();

                if (bankData == null)
                {
                    return NotFound();
                }

                vm.BankNo = bankData.BankNo;
                vm.BankName = bankData.BankName;
                vm.Ntus = bankData.Ntus;
                vm.Initdate = DateTime.ParseExact(bankData.Initdate, "yyyyMMdd", null).ToString("yyyy-MM-dd");
                vm.Initamount = bankData.Initamount;
                vm.Accno = bankData.Accno;

                //清單資料
                var bankList = await _context.Bank10.Select(x => new Bank10List
                {
                    BankNo = x.BankNo,
                    BankName = x.BankName,
                    Ntus = x.Ntus,
                    Initdate = DateTime.ParseExact(bankData.Initdate, "yyyyMMdd", null).ToString("yyyy-MM-dd"),
                    Initamount = x.Initamount,
                    Accno = x.Accno,
                }).ToListAsync();

                if (bankList != null)
                {
                    bankList = bankList.Where(x => x.BankNo == BankNo).ToList();
                    vm.bank10List = bankList;

                    return View(vm);
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception)
            {
                throw;
            }

        }

        /// <summary>
        /// 編輯資料
        /// </summary>
        /// <param name="vm">VendorEditViewModel</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditViewModel vm)
        {
            try
            {
                vm.IsTrue = false;

                if (vm != null)
                {
                    Bank10 updateData = new Bank10
                    {
                        BankNo = vm.BankNo,
                        BankName = vm.BankName,
                        Initdate = string.IsNullOrEmpty(vm.Initdate) ? null : vm.Initdate.Replace("-", ""),
                        Initamount = vm.Initamount,
                        Accno = vm.Accno,
                        Ntus = vm.Ntus,
                    };

                    _context.Bank10.Update(updateData);

                    await _context.SaveChangesAsync();

                    vm.IsTrue = true;
                }
                else
                {
                    vm.IsTrue = false;
                    vm.ErrorMessage = "編輯失敗!";

                    return Json(vm);
                }

                return Json(vm);
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// 刪除資料
        /// </summary>
        /// <param name="BankNo"></param>
        /// <returns></returns>
        public async Task<IActionResult> Delete(string BankNo)
        {
            try
            {
                if (string.IsNullOrEmpty(BankNo))
                {
                    return NotFound();
                }

                var deleteData = await _context.Bank10
                    .Where(x => x.BankNo == BankNo).FirstOrDefaultAsync();

                if (deleteData != null)
                {
                    _context.Bank10.Remove(deleteData);

                    await _context.SaveChangesAsync();
                }

                return Json(true);
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
