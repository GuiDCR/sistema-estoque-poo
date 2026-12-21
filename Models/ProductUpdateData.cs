using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockManager.Models
{
    public record ProductUpdateData
    (
        string? Name = null,
        decimal? SalePrice = null,
        decimal? CostPrice = null,
        int? MinimumStock = null,
        string? Supplier = null,
        string? Brand = null
    );
}
