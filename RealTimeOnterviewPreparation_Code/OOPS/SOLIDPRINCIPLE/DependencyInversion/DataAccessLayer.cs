using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealTimeOnterviewPreparation_Code.OOPS.SOLIDPRINCIPLE.DependencyInversion
{
    public class DataAccessLayer
    {
        public ILogger logger;
        public DataAccessLayer(ILogger _logger) {
            this.logger = _logger;
        }
        public void AddCustomer(string message)
        {
            logger.Log(message);

        }
    }
}
