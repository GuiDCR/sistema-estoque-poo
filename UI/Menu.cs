using Spectre.Console;
using StockManager.Services;
using StockManager.Models;
using System.Reflection.Metadata.Ecma335;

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
            int option = -1;

            do
            {
                try
                {
                    DisplayOptions();
                    option = ReadInt();
                    AnsiConsole.Clear();
                    HandleOption(option);
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
                {
                    AnsiConsole.MarkupLine($"[red]{Markup.Escape(ex.Message)}[/]");
                }
            }
            while (option != 0);

            //Pausa antes de fechar a janela para o usuário ler a mensagem
            Console.WriteLine("Pressione qualquer tecla para sair...");
            Console.ReadKey(true);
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

            Console.Write("Digite o número da opção -> ");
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
                    StockEntry();
                    break;
                case 4:
                    StockExit();
                    break;
                case 5:
                    CheckHistory();
                    break;
                default:
                    AnsiConsole.MarkupLine($"[red]Essa opção não existe.[/]");
                    break;
            }
        }

        private void RegisterProduct()
        {
            AnsiConsole.Write(new Rule("Cadastro de Produtos"));
            AnsiConsole.WriteLine("Preencha os campos do produto");

            string code = AnsiConsole.Prompt(
                new TextPrompt<string>("Código -> ")
                    .Validate(c => !string.IsNullOrWhiteSpace(c), "[red]O código não pode ser vazio[/]"));
            
            string name = AnsiConsole.Prompt(
                new TextPrompt<string>("Nome -> ")
                    .Validate(c => !string.IsNullOrWhiteSpace(c), "[red]O nome não pode ser vazio[/]"));

            decimal salePrice = AnsiConsole.Prompt(
                new TextPrompt<decimal>("Preço de venda -> ")
                    .ValidationErrorMessage("[red]Digite um valor decimal válido[/]")
                    .Validate(s => s >= 0, "[red]O preço não pode ser negativo[/]"));

            decimal costPrice = AnsiConsole.Prompt(
                new TextPrompt<decimal>("Preço de custo -> ")
                    .ValidationErrorMessage("[red]Digite um valor decimal válido[/]")
                    .Validate(s => s >= 0, "[red]O preço não pode ser negativo[/]"));

            int minStock = AnsiConsole.Prompt(
                new TextPrompt<int>("(Opcional) Estoque mínimo -> ")
                    .ValidationErrorMessage("[red]Digite um valor inteiro válido[/]")
                    .Validate(s => s >= 0, "[red]O estoque mínimo não pode ser negativo[/]")
                    .DefaultValue(0));

            var product = new Product(code, name, salePrice, costPrice, minStock);

            string? supplier = AnsiConsole.Prompt(
                new TextPrompt<string>("(Opcional) Fornecedor ->")
                .AllowEmpty());

            string? brand = AnsiConsole.Prompt(
                new TextPrompt<string>("(Opcional) Marca ->")
                .AllowEmpty());

            product.Supplier = supplier;
            product.Brand = brand;

            Service.Register(product);

            DisplayProducts(product);
        }

        private void DisplayStock()
        {
            var currency = new string[] {"R$", "$"};

            if (Service.AllProducts.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]Nenhum produto registrado no momento.[/]");
                return;
            }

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

        private void StockEntry()
        {

            string code = AnsiConsole.Ask<string>("Digite o código do produto -> ");

            var product = Service.FindByCode(code);
            if(product is null)
            {
                AnsiConsole.MarkupLine("[red]Produto não encontrado.[/]");
                return;
            }

            AnsiConsole.MarkupLine($"Produto: [bold]{Markup.Escape(product.Name)}[/] [grey](cód. {Markup.Escape(product.Code)})[/]");

            var quantityPrompt = new TextPrompt<int>("Digite a quantidade -> ")
                .ValidationErrorMessage("[red]Digite um número inteiro válido.[/]")
                .Validate(input => input > 0, "[red]Escolha um valor maior que 0.[/]");

            var quantity = AnsiConsole.Prompt(quantityPrompt);
            Service.RegisterStockEntry(code, quantity);

            AnsiConsole.MarkupLine($"[green]{quantity} unidades de {product.Name} adicionado com sucesso[/]");           
        }
    
        private void StockExit()
        {
            var product = AskProduct();

            if(product is null)
                return;

            AnsiConsole.MarkupLine($"Produto: [bold]{Markup.Escape(product.Name)}[/] [grey](cód. {Markup.Escape(product.Code)})[/]");

            var quantity = AnsiConsole.Prompt(
                new TextPrompt<int>("Digite a quantidade -> ")
                    .ValidationErrorMessage("[red]Digite um número inteiro válido.[/]")
                    .Validate(qty =>
                    {
                        if(qty > product.Quantity)
                        {
                            return ValidationResult.Error("[red]Não é possível remover mais produtos do que existe.[/]");
                        }

                        if(qty <= 0)
                        {
                            return ValidationResult.Error("[red]Não é possível remover uma quantidade menor ou igual a 0.[/]");
                        }

                        return ValidationResult.Success();
                    } 
                    ));

            Service.RegisterStockExit(product.Code, quantity);

            AnsiConsole.MarkupLine($"[green]{quantity} unidades de {product.Name} removido com sucesso[/]");
        }

        private void CheckHistory()
        {
            if (Service.AllMovements.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]Nenhuma movimentação registrada no momento.[/]");
                return;
            }

            var table = new Table();
            table.AddColumns(
                "ID",
                "Código do produto",
                "Nome",
                "Tipo de movimentação",
                "Quantidade",
                "Data de modificação"
                );

            foreach (var movement in Service.AllMovements.OrderByDescending(m => m.Id))
            {
                string productCode = movement.ProductCode;
                string productName = Service.FindByCode(productCode)?.Name ?? "Desconhecido";

                table.AddRow(
                    movement.Id.ToString(),
                    Markup.Escape(productCode),
                    Markup.Escape(productName),
                    movement.Type.ToString(),
                    movement.Quantity.ToString(),
                    movement.Date.ToString()
                    );
            }

            AnsiConsole.Write(new Rule("Histórico de Movimentações"));
            AnsiConsole.Write(Align.Center(table));
        }

        private static void DisplayProducts(IEnumerable<Product> products)
        {
            var items = products.ToList();

            if (items.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]Nenhum produto para exibir.[/]");
                return;
            }

            var table = new Table().Border(TableBorder.Rounded);

            table.AddColumn("Código");
            table.AddColumn("Nome");
            table.AddColumn(new TableColumn("Preço de venda").RightAligned());
            table.AddColumn(new TableColumn("Preço de custo").RightAligned());
            table.AddColumn(new TableColumn("Quantidade").RightAligned());
            table.AddColumn(new TableColumn("Estoque mínimo").RightAligned());
            table.AddColumn("Fornecedor");
            table.AddColumn("Marca");

            foreach (var product in items)
            {
                table.AddRow(
                    Markup.Escape(product.Code),
                    Markup.Escape(product.Name),
                    $"R$ {product.SalePrice:N2}",
                    $"R$ {product.CostPrice:N2}",
                    product.Quantity.ToString(),
                    product.MinimumStock.ToString(),
                    Markup.Escape(product.Supplier ?? "-"),
                    Markup.Escape(product.Brand ?? "-"));
            }

            AnsiConsole.Write(Align.Left(table));
        }
        
        private static void DisplayProducts(Product product)
        {
            DisplayProducts(new[] {product});
        }
        private Product? AskProduct()
        {
            string code = AnsiConsole.Ask<string>("Digite o código do produto -> ");

            var product = Service.FindByCode(code);

            if(product is null)
                AnsiConsole.MarkupLine("[red]Produto não encontrado.[/]");
            
            return product;
        }

        private static int ReadInt(string prompt = "")
        {
            while (true)
            {
                Console.Write(prompt);

                if (int.TryParse(Console.ReadLine(), out int value))
                {
                    return value;
                }

                Console.WriteLine("Valor Inválido. Digite um número inteiro.");
            }
        }
    }
}
