using ERP6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories
{
    public class Pur10Rep : Repository<Pur10>, IPur10Rep
    {
        public Pur10Rep(EEPEF01Context context) : base(context)
        {

        }
    }
}
