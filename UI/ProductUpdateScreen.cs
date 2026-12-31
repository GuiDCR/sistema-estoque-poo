using Spectre.Console;
using StockManager.Models;
using StockManager.Services;
using StockManager.UI.Helpers;

namespace StockManager.UI
{
    public class ProductUpdateScreen
    {
        private readonly Product _product;
        private readonly StockService _service;
        private record Change(string OldValue, string? NewValue);
        private enum Option {Name, SalePrice, CostPrice, MinimumStock, Confirm, Cancel}

        public ProductUpdateScreen(Product product, StockService service)
        {
            _product = product;
            _service = service;
        }

        public void Run()
        {
            var newData = new ProductUpdateData();
            var changes = new Dictionary<Option, Change>();

            while(true)
            {
                AnsiConsole.Write(new Rule("Alteração de Dados"));

                if (!newData.IsEmpty)
                {
                    AnsiConsole.WriteLine("Alterações");
                    
                    foreach(var field in Enum.GetValues<Option>())
                    {
                        if (changes.TryGetValue(field, out var change))
                            AnsiConsole.MarkupLine($"{Translate(field)}: [gray]{change.OldValue}[/] --> {change.NewValue}");
                    }

                    AnsiConsole.WriteLine();

                }

                var option = AnsiConsole.Prompt(
                    new SelectionPrompt<Option>()
                    .Title("Selecione um campo para alterar")
                    .UseConverter(Translate)
                    .AddChoices(Enum.GetValues<Option>())
                    );

                switch (option)
                {
                    case Option.Name:
                        newData.Name = InputHelper.AskText("Digite o novo nome -> ");
                        changes[option] = new Change(_product.Name, newData.Name);
                        break;

                    case Option.SalePrice:
                        newData.SalePrice = InputHelper.AskPrice("Digite o novo preço de venda -> ");
                        changes[option] = new Change(_product.SalePrice.ToString(), newData.SalePrice.ToString());
                        break;

                    case Option.CostPrice:
                        newData.CostPrice = InputHelper.AskPrice("Digite o novo preço de custo -> ");
                        changes[option] = new Change(_product.CostPrice.ToString(), newData.CostPrice.ToString());
                        break;

                    case Option.MinimumStock:
                        newData.MinimumStock = InputHelper.AskQuantityInt("Digite o novo estoque mínimo -> ");
                        changes[option] = new Change(_product.MinimumStock.ToString(), newData.MinimumStock.ToString());
                        break;

                    case Option.Confirm:

                        AnsiConsole.Clear();

                        if (!newData.IsEmpty)
                        {
                            _service.UpdateProduct(_product.Code, newData);
                            AnsiConsole.MarkupLine("[green]Dados alterados com sucesso![/]");
                        }
                        else
                        {
                            AnsiConsole.WriteLine("Nenhum campo foi alterado");
                        }
                        return;

                    default:
                        return;
                }

                AnsiConsole.Clear();
            }
        }

        private string Translate(Option option) => option switch
        {
            Option.Name => "Nome",
            Option.SalePrice => "Preço de Venda",
            Option.CostPrice => "Preço de Custo",
            Option.MinimumStock => "Estoque Mínimo",
            Option.Confirm => "[green]Confirmar[/]",
            Option.Cancel => "[red]Cancelar[/]",
            _ => option.ToString()
        };

    }
}
