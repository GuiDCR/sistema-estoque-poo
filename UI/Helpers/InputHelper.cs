using Spectre.Console;
using StockManager.Models;
using StockManager.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockManager.UI.Helpers
{
    public static class InputHelper
    {

        public static string AskText(string label)
        {
            string text = AnsiConsole.Prompt(
                new TextPrompt<string>(label)
                    .Validate(c => !string.IsNullOrWhiteSpace(c), "[red]Esse campo não pode ser vazio[/]"));

            return text;
        }

        public static string? AskOptionalText(string label)
        {
            string? text = AnsiConsole.Prompt(
                new TextPrompt<string>(label)
                .AllowEmpty());

            return text;
        }

        /// <summary>
        /// Invoca prompt que recebe apenas valores monetários
        /// </summary>
        /// <param name="label"></param>
        /// <returns></returns>
        public static decimal AskPrice(string label)
        {
            var prompt = new TextPrompt<decimal>(label)
                .ValidationErrorMessage("[red]Digite um valor decimal válido[/]")
                .Validate(s => s >= 0, "[red]O preço não pode ser negativo[/]");

            return AnsiConsole.Prompt(prompt);
        }

        /// <summary>
        /// Invoca um prompt que permite apenas valores que representam quantidades
        /// </summary>
        /// <param name="label"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static int AskQuantityInt(string label, int? defaultValue = null)
        {
            var prompt = new TextPrompt<int>(label)
                    .ValidationErrorMessage("[red]Digite um valor inteiro válido[/]")
                    .Validate(s => s >= 0, "[red]Esse campo não pode ser negativo[/]");

            if (defaultValue.HasValue)
            {
                prompt.DefaultValue(defaultValue.Value);
            }

            return AnsiConsole.Prompt(prompt);
        }


    }
}
