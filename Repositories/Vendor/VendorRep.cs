using ERP6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories
{
    public class VendorRep : Repository<Vendor10>, IVendorRep
    {
        public VendorRep(EEPEF01Context context) : base(context)
        {
        }
    }
}
