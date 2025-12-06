using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryMAUI.Services
{
    internal class AppState
    {
        public List<InventoryLot> InventoryLots { get; set; } = new();
        public List<ProductRecommendation> Recommendations { get; set; } = new();
    }
}
