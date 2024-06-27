using ERP6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories
{
    public class PCheck10Rep : Repository<Pcheck10>, IPCheck10Rep
    {
        public PCheck10Rep(EEPEF01Context context) : base(context)
        {

        }
    }
}
