using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockManager.Models
{
    /// <summary>
    /// Data Transfer Object que transporta os dados do produto a ser atualizado, tem valor null para campos não alterados
    /// </summary>
    public record ProductUpdateData
    {
        public string? Name { get; set; } = null;
        public decimal? SalePrice { get; set; } = null;
        public decimal? CostPrice { get; set; } = null;
        public int? MinimumStock { get; set; } = null;
        public bool IsEmpty => this == new ProductUpdateData();
    }
}
