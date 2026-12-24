using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockManager.Models
{
    //Guarda o que o usuário alterar fica null caso não mude
    public record ProductUpdateData
    (
        string? Name = null,
        decimal? SalePrice = null,
        decimal? CostPrice = null,
        int? MinimumStock = null
    )
    {
        public bool IsEmpty => this == new ProductUpdateData();
    }
}
