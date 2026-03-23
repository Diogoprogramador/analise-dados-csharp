using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using CsvHelper;
using System.Globalization;
using Newtonsoft.Json;
using ScottPlot;

namespace AnaliseDados
{
    public class AnalisadorDados
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== Análise de Dados com C# e Gráficos ===");
            
            // Exemplo 1: Análise de dados CSV
            AnalisarDadosCSV();
            
            // Exemplo 2: Análise estatística básica
            AnalisarEstatisticaBasica();
            
            // Exemplo 3: Agrupamento e agregação
            AnalisarAgrupamento();
            
            // Exemplo 4: Criar gráficos
            CriarGraficos();
        }
        
        static void AnalisarDadosCSV()
        {
            Console.WriteLine("\n--- Análise de Dados CSV ---");
            
            // Criar dados de exemplo
            var dadosExemplo = new List<DadoExemplo>
            {
                new() { Nome = "Produto A", Categoria = "Eletrônicos", Valor = 1500.50m, Quantidade = 10, Data = DateTime.Now.AddDays(-30) },
                new() { Nome = "Produto B", Categoria = "Eletrônicos", Valor = 800.00m, Quantidade = 15, Data = DateTime.Now.AddDays(-25) },
                new() { Nome = "Produto C", Categoria = "Roupas", Valor = 120.00m, Quantidade = 50, Data = DateTime.Now.AddDays(-20) },
                new() { Nome = "Produto D", Categoria = "Roupas", Valor = 89.90m, Quantidade = 30, Data = DateTime.Now.AddDays(-15) },
                new() { Nome = "Produto E", Categoria = "Alimentos", Valor = 25.50m, Quantidade = 100, Data = DateTime.Now.AddDays(-10) }
            };
            
            // Salvar como CSV
            var csvPath = "dados_exemplo.csv";
            using (var writer = new StreamWriter(csvPath))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csv.WriteRecords(dadosExemplo);
            }
            
            Console.WriteLine($"Dados salvos em {csvPath}");
            
            // Ler e analisar o CSV
            using (var reader = new StreamReader(csvPath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                var registros = csv.GetRecords<DadoExemplo>().ToList();
                
                Console.WriteLine($"Total de registros: {registros.Count}");
                Console.WriteLine($"Valor total: {registros.Sum(r => r.Valor * r.Quantidade):C}");
                Console.WriteLine($"Valor médio: {registros.Average(r => r.Valor):C}");
            }
        }
        
        static void AnalisarEstatisticaBasica()
        {
            Console.WriteLine("\n--- Análise Estatística Básica ---");
            
            var numeros = new[] { 15, 23, 8, 42, 16, 7, 31, 19, 28, 12 };
            
            Console.WriteLine($"Dados: [{string.Join(", ", numeros)}]");
            Console.WriteLine($"Média: {numeros.Average():F2}");
            Console.WriteLine($"Máximo: {numeros.Max()}");
            Console.WriteLine($"Mínimo: {numeros.Min()}");
            Console.WriteLine($"Soma: {numeros.Sum()}");
            Console.WriteLine($"Contagem: {numeros.Count()}");
            
            var ordenados = numeros.OrderBy(x => x).ToArray();
            double mediana = ordenados.Length % 2 == 0 
                ? (ordenados[ordenados.Length/2 - 1] + ordenados[ordenados.Length/2]) / 2.0
                : ordenados[ordenados.Length/2];
            Console.WriteLine($"Mediana: {mediana:F2}");
        }
        
        static void AnalisarAgrupamento()
        {
            Console.WriteLine("\n--- Análise de Agrupamento ---");
            
            var dados = new List<Venda>
            {
                new() { Produto = "Notebook", Categoria = "Eletrônicos", Valor = 3500, Regiao = "Sul" },
                new() { Produto = "Celular", Categoria = "Eletrônicos", Valor = 1200, Regiao = "Sudeste" },
                new() { Produto = "Camisa", Categoria = "Roupas", Valor = 89, Regiao = "Nordeste" },
                new() { Produto = "TV", Categoria = "Eletrônicos", Valor = 2100, Regiao = "Sul" },
                new() { Produto = "Calça", Categoria = "Roupas", Valor = 150, Regiao = "Sudeste" },
                new() { Produto = "Tablet", Categoria = "Eletrônicos", Valor = 800, Regiao = "Nordeste" }
            };
            
            // Agrupar por categoria
            var porCategoria = dados.GroupBy(x => x.Categoria)
                .Select(g => new {
                    Categoria = g.Key,
                    TotalVendas = g.Sum(x => x.Valor),
                    Quantidade = g.Count(),
                    Media = g.Average(x => x.Valor)
                });
            
            Console.WriteLine("Análise por Categoria:");
            foreach (var grupo in porCategoria)
            {
                Console.WriteLine($"  {grupo.Categoria}: {grupo.Quantidade} vendas, Total: {grupo.TotalVendas:C}, Média: {grupo.Media:C}");
            }
            
            // Agrupar por região
            var porRegiao = dados.GroupBy(x => x.Regiao)
                .Select(g => new {
                    Regiao = g.Key,
                    TotalVendas = g.Sum(x => x.Valor),
                    Quantidade = g.Count()
                });
            
            Console.WriteLine("\nAnálise por Região:");
            foreach (var grupo in porRegiao)
            {
                Console.WriteLine($"  {grupo.Regiao}: {grupo.Quantidade} vendas, Total: {grupo.TotalVendas:C}");
            }
        }
        
        static void CriarGraficos()
        {
            Console.WriteLine("\n--- Criando Gráficos ---");
            
            // Dados para os gráficos
            var dadosVendas = new List<Venda>
            {
                new() { Produto = "Notebook", Categoria = "Eletrônicos", Valor = 3500, Regiao = "Sul" },
                new() { Produto = "Celular", Categoria = "Eletrônicos", Valor = 1200, Regiao = "Sudeste" },
                new() { Produto = "Camisa", Categoria = "Roupas", Valor = 89, Regiao = "Nordeste" },
                new() { Produto = "TV", Categoria = "Eletrônicos", Valor = 2100, Regiao = "Sul" },
                new() { Produto = "Calça", Categoria = "Roupas", Valor = 150, Regiao = "Sudeste" },
                new() { Produto = "Tablet", Categoria = "Eletrônicos", Valor = 800, Regiao = "Nordeste" },
                new() { Produto = "Tênis", Categoria = "Roupas", Valor = 250, Regiao = "Sul" },
                new() { Produto = "Fone", Categoria = "Eletrônicos", Valor = 300, Regiao = "Sudeste" }
            };
            
            // Gráfico 1: Barras - Vendas por Categoria
            CriarGraficoBarrasPorCategoria(dadosVendas);
            
            // Gráfico 2: Pizza - Distribuição por Região
            CriarGraficoPizzaPorRegiao(dadosVendas);
            
            // Gráfico 3: Linha - Tendência de Valores
            CriarGraficoLinhaValores(dadosVendas);
            
            Console.WriteLine("Gráficos salvos como arquivos PNG:");
            Console.WriteLine("- grafico_barras_categorias.png");
            Console.WriteLine("- grafico_pizza_regioes.png");
            Console.WriteLine("- grafico_linha_valores.png");
        }
        
        static void CriarGraficoBarrasPorCategoria(List<Venda> dados)
        {
            var dadosPorCategoria = dados.GroupBy(x => x.Categoria)
                .Select(g => new { Categoria = g.Key, Total = g.Sum(x => x.Valor) })
                .ToList();
            
            var plt = new Plot();
            
            var categorias = dadosPorCategoria.Select(x => x.Categoria).ToArray();
            var valores = dadosPorCategoria.Select(x => (double)x.Total).ToArray();
            var posicoes = Generate.Consecutive(valores.Length);
            
            var bar = plt.Add.Bars(valores, posicoes);
            
            plt.Title("Vendas Totais por Categoria");
            plt.YLabel("Valor (R$)");
            plt.XLabel("Categoria");
            
            plt.SavePng("grafico_barras_categorias.png", 600, 400);
        }
        
        static void CriarGraficoPizzaPorRegiao(List<Venda> dados)
        {
            var dadosPorRegiao = dados.GroupBy(x => x.Regiao)
                .Select(g => new { Regiao = g.Key, Total = g.Sum(x => x.Valor) })
                .ToList();
            
            var plt = new Plot();
            
            var regioes = dadosPorRegiao.Select(x => x.Regiao).ToArray();
            var valores = dadosPorRegiao.Select(x => (double)x.Total).ToArray();
            var cores = new[] { ScottPlot.Color.FromHex("#FF6B6B"), ScottPlot.Color.FromHex("#4ECDC4"), ScottPlot.Color.FromHex("#45B7D1") };
            
            var pie = plt.Add.Pie(valores);
            
            plt.Title("Distribuição de Vendas por Região");
            
            plt.SavePng("grafico_pizza_regioes.png", 600, 400);
        }
        
        static void CriarGraficoLinhaValores(List<Venda> dados)
        {
            var plt = new Plot();
            
            var valores = dados.Select(x => (double)x.Valor).ToArray();
            var posicoes = Enumerable.Range(1, dados.Count).Select(i => (double)i).ToArray();
            
            plt.Add.Scatter(posicoes, valores);
            
            plt.Title("Valores das Vendas");
            plt.YLabel("Valor (R$)");
            plt.XLabel("Produto");
            
            plt.SavePng("grafico_linha_valores.png", 600, 400);
        }
    }
    
    public class DadoExemplo
    {
        public string Nome { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public int Quantidade { get; set; }
        public DateTime Data { get; set; }
    }
    
    public class Venda
    {
        public string Produto { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public string Regiao { get; set; } = string.Empty;
    }
}
