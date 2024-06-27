using ERP6.Repositories;
using System.Threading.Tasks;

namespace ERP6.Services
{
    public class VendorService : IVendorService
    {
        private IVendorRep _vendorRep;

        public VendorService(IVendorRep vendorRep)
        {
            _vendorRep = vendorRep;
        }
    }
}
