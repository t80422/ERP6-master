using ERP6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories
{
    public class Accno10Rep:Repository<Accno10>,IAccno10Rep
    {
        public Accno10Rep(EEPEF01Context context) : base(context)
        {

        }
    }
}
