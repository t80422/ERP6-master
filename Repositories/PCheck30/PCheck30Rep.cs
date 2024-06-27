using ERP6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories
{
    public class PCheck30Rep : Repository<Pcheck30>, IPCheck30Rep
    {
        public PCheck30Rep(EEPEF01Context context) : base(context)
        {

        }
    }
}
