using ERP6.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories
{
    public class CustomerRep:Repository<Cstm10>,ICustomerRep
    {
        public CustomerRep(EEPEF01Context context) : base(context)
        {

        }

        public async Task<IEnumerable<Cstm10>> SearchAsync(Cstm10 criteria)
        {
            var query = _context.Cstm10.AsQueryable();

            if (criteria != null)
            {
                //客戶編號
                if (!string.IsNullOrEmpty(criteria.CoNo))
                    query = query.Where(x => x.CoNo.Contains(criteria.CoNo));

                //統一編號
                if (!string.IsNullOrEmpty(criteria.Uniform))
                    query = query.Where(x => x.Uniform.Contains(criteria.Uniform));

                //客戶類別
                if (!string.IsNullOrEmpty(criteria.CusType))
                    query =  query.Where(x => x.CusType == criteria.CusType);

                //客戶簡稱
                if (!string.IsNullOrEmpty(criteria.Coname))
                    query =  query.Where(x => x.Coname.Contains(criteria.Coname));

                //公司名稱
                if (!string.IsNullOrEmpty(criteria.Company))
                    query =  query.Where(x => x.Company.Contains(criteria.Company));

                //發票抬頭
                if (!string.IsNullOrEmpty(criteria.Invocomp))
                    query =  query.Where(x => x.Invocomp.Contains(criteria.Invocomp));

                //結帳日期
                if (!string.IsNullOrEmpty(criteria.Dlien))
                    query =  query.Where(x => x.Dlien == criteria.Dlien);

                //電話一
                if (!string.IsNullOrEmpty(criteria.Tel1))
                    query =  query.Where(x => x.Tel1.Contains(criteria.Tel1));

                //負責人
                if (!string.IsNullOrEmpty(criteria.Boss))
                    query =  query.Where(x => x.Boss.Contains(criteria.Boss));

                //傳真
                if (!string.IsNullOrEmpty(criteria.Fax))
                    query =  query.Where(x => x.Fax.Contains(criteria.Fax));

                //負責業務
                if (!string.IsNullOrEmpty(criteria.PeNo))
                    query =  query.Where(x => x.PeNo == criteria.PeNo);

                //電話二
                if (!string.IsNullOrEmpty(criteria.Tel2))
                    query =  query.Where(x => x.Tel2.Contains(criteria.Tel2));

                //聯絡人
                if (!string.IsNullOrEmpty(criteria.Sales))
                    query =  query.Where(x => x.Sales.Contains(criteria.Sales));

                //行動電話
                if (!string.IsNullOrEmpty(criteria.Mobile))
                    query =  query.Where(x => x.Mobile.Contains(criteria.Mobile));

                //司機
                if (!string.IsNullOrEmpty(criteria.DriveNo))
                    query =  query.Where(x => x.DriveNo == criteria.DriveNo);

                //通訊地址
                if (!string.IsNullOrEmpty(criteria.Compaddr))
                    query =  query.Where(x => x.Compaddr.Contains(criteria.Compaddr));

                //稅別
                if (!string.IsNullOrEmpty(criteria.TaxType))
                    query =  query.Where(x => x.TaxType == criteria.TaxType);

                //稅率
                if (criteria.Taxrate != null)
                    query =  query.Where(x => x.Taxrate == criteria.Taxrate);

                //倉庫地址
                if (!string.IsNullOrEmpty(criteria.Sendaddr))
                    query =  query.Where(x => x.Sendaddr.Contains(criteria.Sendaddr));

                //區域類別
                if (!string.IsNullOrEmpty(criteria.AreaNo))
                    query =  query.Where(x => x.AreaNo == criteria.AreaNo);

                //營業項目
                if (!string.IsNullOrEmpty(criteria.Product))
                    query =  query.Where(x => x.Product.Contains(criteria.Product));

                //單價列印
                if (!string.IsNullOrEmpty(criteria.PrintPrice))
                    query =  query.Where(x => x.PrintPrice == criteria.PrintPrice);

                //售價類別
                if (!string.IsNullOrEmpty(criteria.PriceType))
                    query =  query.Where(x => x.PriceType == criteria.PriceType);

                //現金扣%
                if (criteria.Discount != null)
                    query =  query.Where(x => x.Discount == criteria.Discount);

                //計價幣別
                if (!string.IsNullOrEmpty(criteria.Ntus))
                    query =  query.Where(x => x.Ntus == criteria.Ntus);

                //付款帳號
                if (!string.IsNullOrEmpty(criteria.Payaccount))
                    query =  query.Where(x => x.Payaccount.Contains(criteria.Payaccount));

                //付款銀行
                if (!string.IsNullOrEmpty(criteria.Paybank))
                    query =  query.Where(x => x.Paybank == criteria.Paybank);

                //付款方式
                if (!string.IsNullOrEmpty(criteria.Payment))
                    query =  query.Where(x => x.Payment.Contains(criteria.Payment));

                //電子郵件
                if (!string.IsNullOrEmpty(criteria.Email))
                    query =  query.Where(x => x.Email.Contains(criteria.Email));

                //票期天數
                if (criteria.ChehkDay != null)
                    query =  query.Where(x => x.ChehkDay == criteria.ChehkDay);

                //網址
                if (!string.IsNullOrEmpty(criteria.Www))
                    query =  query.Where(x => x.Www.Contains(criteria.Www));

                //備註
                if (!string.IsNullOrEmpty(criteria.Memo))
                    query =  query.Where(x => x.Memo.Contains(criteria.Memo));
            }
            return await query.ToListAsync();
        }
    }
}
