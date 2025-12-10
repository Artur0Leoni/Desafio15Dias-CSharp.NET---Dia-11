using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        
        List<Venda> vendas = new List<Venda>
        {
            new Venda { Produto = "Mouse Gamer", Categoria = "Periféricos", Preco = 120m },
            new Venda { Produto = "Teclado Mecânico", Categoria = "Periféricos", Preco = 350m },
            new Venda { Produto = "SSD 1TB", Categoria = "Hardware", Preco = 450m },
            new Venda { Produto = "Placa de Vídeo", Categoria = "Hardware", Preco = 2500m },
            new Venda { Produto = "Monitor 144hz", Categoria = "Monitores", Preco = 900m },
            new Venda { Produto = "Monitor 240hz", Categoria = "Monitores", Preco = 1500m },
        };

        Console.WriteLine("RELATÓRIO DE VENDAS\n");

       
        var relatorio = vendas
            .GroupBy(v => v.Categoria)
            .Select(g => new
            {
                Categoria = g.Key,
                Quantidade = g.Count(),
                Total = g.Sum(v => v.Preco),
                Media = g.Average(v => v.Preco)
            })
            .OrderByDescending(r => r.Total)
            .ToList();

        
        foreach (var item in relatorio)
        {
            Console.WriteLine($"Categoria: {item.Categoria}");
            Console.WriteLine($" - Quantidade vendida: {item.Quantidade}");
            Console.WriteLine($" - Total arrecadado: R$ {item.Total}");
            Console.WriteLine($" - Preço médio: R$ {item.Media:F2}");
            Console.WriteLine();
        }

        
        var maisLucrativa = relatorio.First();

        Console.WriteLine("CATEGORIA MAIS LUCRATIVA");
        Console.WriteLine($"Categoria: {maisLucrativa.Categoria}");
        Console.WriteLine($"Total arrecadado: R$ {maisLucrativa.Total}");
    }
}

public class Venda
{
    public string Produto { get; set; }
    public string Categoria { get; set; }
    public decimal Preco { get; set; }
}