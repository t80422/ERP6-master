using ERP6.Models;
using ERP6.Repositories.USERS;
using ERP6.ViewModels.User;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using NETCore.Encrypt;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Controllers
{
    // 使用者
    public class UserController : Controller
    {
        private readonly IUserRep _userRep;

        public UserController(IUserRep userRep)
        {
            _userRep = userRep;
        }

        // 列表
        public async Task<IActionResult> Index(Users filter)
        {
            var datas = await _userRep.GetListAsync(filter);
            var vm = new UserListVM()
            {
                List = datas,
                Users = new Users()
            };

            return View(vm);
        }

        [HttpGet]
        // 詳細
        public async Task<IActionResult> Detail(string userId)
        {
            var data = await _userRep.GetByIdAsync(userId);
            if (data == null) return NotFound();
            return Json(data);
        }

        // 新增頁面
        public IActionResult Add()
        {
            var model = new Users();
            return View(model);
        }

        // 新增提交
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(Users model, string comfirmPsw)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            // 檢查必填欄位
            if (string.IsNullOrEmpty(model.Userid))
            {
                ModelState.AddModelError("Userid", "帳號為必填欄位");
                return View(model);
            }

            if (string.IsNullOrEmpty(model.Username))
            {
                ModelState.AddModelError("Username", "名稱為必填欄位");
                return View(model);
            }

            if (string.IsNullOrEmpty(model.Newpwd))
            {
                ModelState.AddModelError("Newpwd", "密碼為必填欄位");
                return View(model);
            }

            if (string.IsNullOrEmpty(comfirmPsw))
            {
                ModelState.AddModelError("comfirmPsw", "確認密碼為必填欄位");
                return View(model);
            }
            else
            {
                if (model.Newpwd != comfirmPsw)
                {
                    ModelState.AddModelError("comfirmPsw", "確認密碼與密碼不符");
                    return View(model);
                }
            }

            // 檢查使用者ID是否已存在
            var existingUser = await _userRep.GetByIdAsync(model.Userid);
            if (existingUser != null)
            {
                ModelState.AddModelError("Userid", "該帳號已存在");
                return View(model);
            }

            // 密碼加密，並將Newpwd值設置到Pwd欄位
            if (!string.IsNullOrEmpty(model.Newpwd))
            {
                // 使用 SHA256 加密密碼
                model.Newpwd = EncryptPwd(model.Newpwd);
            }

            // 設置創建時間和其他預設值
            model.Permissions = "99"; // 預設權限

            // 儲存使用者
            try
            {
                await _userRep.AddAsync(model);
                await _userRep.SaveAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"新增使用者時發生錯誤: {ex.Message}");
                return View(model);
            }
        }

        // 編輯頁面
        public async Task<IActionResult> Edit(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return NotFound();
            }

            var model = await _userRep.GetByIdAsync(userId);
            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        // 編輯提交
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Users model, string comfirmPsw)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 檢查必填欄位
            if (string.IsNullOrEmpty(model.Userid))
            {
                ModelState.AddModelError("Userid", "帳號為必填欄位");
                return View(model);
            }

            if (string.IsNullOrEmpty(model.Username))
            {
                ModelState.AddModelError("Username", "名稱為必填欄位");
                return View(model);
            }

            // 如果有輸入新密碼，則需要驗證確認密碼
            if (!string.IsNullOrEmpty(model.Newpwd))
            {
                if (string.IsNullOrEmpty(comfirmPsw))
                {
                    ModelState.AddModelError("comfirmPsw", "確認密碼為必填欄位");
                    return View(model);
                }

                if (model.Newpwd != comfirmPsw)
                {
                    ModelState.AddModelError("comfirmPsw", "確認密碼與密碼不符");
                    return View(model);
                }

                // 加密新密碼
                model.Newpwd = EncryptPwd(model.Newpwd);
            }

            try
            {
                var existingUser = await _userRep.GetByIdAsync(model.Userid);
                if (existingUser == null)
                {
                    return NotFound();
                }

                // 更新資料
                existingUser.Username = model.Username;
                existingUser.Description = model.Description;
                existingUser.Newpwd = model.Newpwd;

                await _userRep.SaveAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"修改使用者時發生錯誤: {ex.Message}");
                return View(model);
            }
        }

        // 刪除
        [HttpPost]
        public async Task<IActionResult> Delete(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return NotFound();
            }

            var model = await _userRep.GetByIdAsync(userId);

            if (model == null)
            {
                return NotFound();
            }

            try
            {
                _userRep.Delete(model);
                await _userRep.SaveAsync();
                return Json(new {success=true});
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "刪除過程中發生錯誤: " + ex.Message });
            }
        }

        /// <summary>
        /// 加密密碼 (SHA256)
        /// </summary>
        /// <param name="pwd">原始密碼</param>
        /// <returns>加密後的密碼</returns>
        private string EncryptPwd(string pwd)
        {
            //SHA256
            var hashed = EncryptProvider.Sha256(pwd);
            return hashed;
        }
    }
}
