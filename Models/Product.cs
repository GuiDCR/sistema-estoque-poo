using System.Diagnostics.CodeAnalysis;

namespace StockManager.Models
{
    public class Product
    {
        public string Code { get; private set; }
        public string Name { get; private set; }
        public decimal SalePrice { get; private set; }
        public decimal CostPrice { get; private set; }
        public int Quantity { get; private set; } = 0;
        public int MinimumStock { get; private set; }
        public bool IsActive { get; private set; } = true;
        public string? Supplier { get; set; }
        public string? Brand { get; set; }

        public Product(string code, string name, decimal salePrice, decimal costPrice, int minStock = 0)
        { 
            ValidateText(code, "Código");
            ValidateText(name, "Nome");
            ValidateNotNegative(salePrice, "Preço de venda");
            ValidateNotNegative(costPrice, "Preço de custo");
            ValidateNotNegative(minStock, "Estoque Mínimo");

            Code = code;
            Name = name;
            SalePrice = salePrice;
            CostPrice = costPrice;
            MinimumStock = minStock;
        }

        public void Update(ProductUpdateData data)
        {
            string name = data.Name ?? Name;
            decimal salePrice = data.SalePrice ?? SalePrice;
            decimal costPrice = data.CostPrice ?? CostPrice;
            int minStock = data.MinimumStock ?? MinimumStock;

            ValidateText(name, "Nome");
            ValidateNotNegative(salePrice, "Preço de venda");
            ValidateNotNegative(costPrice, "Preço de custo");
            ValidateNotNegative(minStock, "Estoque Mínimo");

            Name = name;
            SalePrice = salePrice;
            CostPrice = costPrice;
            MinimumStock = minStock;
        }
       
        public void AddStock(int qty)
        {
            if(qty <= 0)
            {
                throw new ArgumentException("A quantidade a ser adicionada não pode ser menor ou igual a zero");
            }

            Quantity += qty;
        }

        public void RemoveStock(int qty)
        {
            if(qty <= 0)
            {
                throw new ArgumentException("A quantidade a ser removida não pode ser menor ou igual a zero");
            }

            if(qty > Quantity)
            {
                throw new InvalidOperationException("A quantidade a ser removida não pode ser maior que a atual");
            }

            Quantity -= qty;
        }

        public void Enable()
        {
            IsActive = true;
        }

        public void Disable()
        {
            if (!IsActive)
                return;

            IsActive = false;

        }

        public static void ValidateNotNegative(decimal value, string fieldName)
        {
            
            if (value < 0)
            {
                throw new ArgumentException($"O {fieldName} não pode ser negativo");
            }
        }

        public static void ValidateText([NotNull] string? text, string fieldName)
        {
            if (String.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException($"O(A) {fieldName} não pode ser vazio(a)");
            }
        }
    }
}
