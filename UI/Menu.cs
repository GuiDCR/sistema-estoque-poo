using Spectre.Console;
using StockManager.Services;
using StockManager.Models;

namespace StockManager.UI
{
    public class Menu
    {
        private StockService Service { get; }

        public Menu(StockService service)
        {
            Service = service;
        }

        public void Run()
        {
            int option;

            do
            {
                DisplayOptions();
                option = ReadInt();
                HandleOption(option);
            }
            while (option != 0);
        }
        private static void DisplayOptions()
        {
            Console.WriteLine();
            Console.WriteLine("Escolha uma ação:");
            Console.WriteLine("(1) Consultar estoque");
            Console.WriteLine("(2) Cadastrar novo produto");
            Console.WriteLine("Movimentações de Estoque");
            Console.WriteLine("├──(3) Entrada");
            Console.WriteLine("├──(4) Saída");
            Console.WriteLine("└──(5) Ver histórico");
            Console.WriteLine();
            Console.WriteLine("(0) Sair\n");

            Console.Write("Digite o número da opção ->");
        }

        private void HandleOption(int option)
        {

            switch (option)
            {
                case 0:
                    break;
                case 1:
                    DisplayStock();
                    break;
                case 2:
                    RegisterProduct();
                    break;
                case 3:
                    break;
                case 4:
                    break;
                default:
                    break;
            }
        }

        private void RegisterProduct()
        {
            Console.Clear();
            AnsiConsole.Write(new Rule("Cadastro de Produtos"));

            try
            {
                Console.WriteLine("Preencha os campos do produto");

                Console.Write("Código -> ");
                string? code = Console.ReadLine();
                Product.ValidateText(code, "Código");
                
                Console.Write("Nome -> ");
                string? name = Console.ReadLine();
                Product.ValidateText(name, "Nome");

                decimal salePrice = ReadDecimal("Preço de venda -> ");
                Product.ValidateNotNegative(salePrice, "Preço de Venda");

                decimal costPrice = ReadDecimal("Preço de custo -> ");
                Product.ValidateNotNegative(costPrice, "Preço de Custo");

                int minStock = ReadInt("Estoque mínimo (0 para nenhum) -> ");          
                Product.ValidateNotNegative(minStock, "Estoque Mínimo");

                var product = new Product(code, name, salePrice, costPrice, minStock);

                Console.Write("(Opcional) Fornecedor -> ");
                string? supplier = Console.ReadLine();
                product.Supplier = string.IsNullOrWhiteSpace(supplier) ? null : supplier;


                Console.Write("(Opcional) Marca -> ");
                string? brand = Console.ReadLine();
                product.Brand = string.IsNullOrWhiteSpace(brand) ? null : brand;

                Service.Register(product);

                AnsiConsole.MarkupLine("[Green1]Produto cadastrado com sucesso![/]");

            }
            catch(ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch(InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
               
        }

        private void DisplayStock()
        {
            var currency = new string[] {"R$", "$"};

            Console.Clear();

            var table = new Table();
            table.AddColumns(
                "Código",
                "Nome",
                "Preço de venda",
                "Preço de custo",
                "Quantidade",
                "Estoque mínimo",
                "Fornecedor",
                "Marca"
                );
            
            foreach(var product in Service.AllProducts)
            {
                table.AddRow(
                    Markup.Escape(product.Code),
                    Markup.Escape(product.Name),
                    Markup.Escape(currency[0] + product.SalePrice),
                    Markup.Escape(currency[0] + product.CostPrice),
                    product.Quantity.ToString(),
                    product.MinimumStock.ToString(),
                    Markup.Escape(product.Supplier ?? ""),
                    Markup.Escape(product.Brand ?? "")
                    );
            }

            AnsiConsole.Write(new Rule("Consulta de Estoque"));
            AnsiConsole.Write(Align.Center(table));
        }

        private void CheckHistory()
        {

        }

        private void StockEntry()
        {

        }

        private void StockExit()
        {

        }

        private static int ReadInt(string prompt = "")
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            bool isInt = int.TryParse(input, out int value);

            if (!isInt)
            {
                throw new ArgumentException("Valor inválido. Digite um número inteiro.");
            }

            return value;
        }

        private static decimal ReadDecimal(string prompt = "")
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            bool isDecimal = decimal.TryParse(input, out decimal value);

            if(!isDecimal)
            {   
                throw new ArgumentException("Valor inválido. Digite um número decimal. Ex: '2,50'");
            }

            return value;
        }

    }
}
