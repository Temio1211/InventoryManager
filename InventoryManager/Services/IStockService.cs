using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace InventoryManager.Services
{
    public interface IStockService
    {
        void AddIncome(int productId, int quantity, string comment);
        void AddOutcome(int productId, int quantity, string comment);
    }
}