# 📊 Análise de Dados com C# e Gráficos

Projeto completo para análise de dados em C# com visualizações gráficas, pronto para subir no GitHub.

## ✨ Recursos

- **📈 Análise de CSV**: Leitura e escrita de arquivos CSV
- **📊 Gráficos Interativos**: Barras, pizza e linhas com ScottPlot
- **📐 Estatística Básica**: Média, mediana, máximo, mínimo
- **🗂️ Agrupamento**: Análise por categorias e regiões
- **📄 Suporte a JSON**: Processamento de dados JSON

## 🚀 Como Executar

1. **Instalar .NET SDK 8.0+**
   ```bash
   # Linux/Mac
   curl -sSL https://dot.net/v1/dotnet-install.sh | bash
   
   # Windows
   # Baixe em https://dotnet.microsoft.com/download
   ```

2. **Executar o projeto**
   ```bash
   dotnet run
   ```

3. **Verificar os gráficos gerados**
   - `grafico_barras_categorias.png`
   - `grafico_pizza_regioes.png`
   - `grafico_linha_valores.png`

## 📁 Estrutura do Projeto

```
dados2/
├── Program.cs              # Código principal com análises e gráficos
├── AnaliseDados.csproj     # Configuração do projeto
├── README.md              # Documentação
├── .gitignore             # Arquivos ignorados pelo Git
└── dados_exemplo.csv      # Dados gerados automaticamente
```

## 📚 Bibliotecas Utilizadas

- **ScottPlot**: Criação de gráficos profissionais
- **CsvHelper**: Manipulação de arquivos CSV
- **Newtonsoft.Json**: Processamento de JSON
- **System.Data.SqlClient**: Conexão com SQL Server

## 📊 Tipos de Gráficos

### 1. Gráfico de Barras
- Vendas totais por categoria
- Comparação visual entre diferentes grupos

### 2. Gráfico de Pizza
- Distribuição por região
- Proporções percentuais

### 3. Gráfico de Linhas
- Tendência de valores
- Evolução temporal

## 🔧 Exemplos de Análise

O projeto demonstra:
- Análise de vendas por categoria e região
- Cálculos estatísticos (média, mediana, etc.)
- Agrupamento e agregação de dados
- Geração automática de visualizações

## 🎯 Personalização

### Adicionar Novos Dados
```csharp
var novosDados = new List<Venda>
{
    new() { Produto = "Seu Produto", Categoria = "Categoria", Valor = 1000, Regiao = "Sua Região" }
};
```

### Criar Novos Gráficos
```csharp
var plt = new Plot(800, 600);
plt.Add.Bars(seusDados);
plt.SavePng("novo_grafico.png");
```

## 🌐 Pronto para GitHub

Este projeto já está configurado com:
- `.gitignore` completo
- README em português
- Código bem documentado
- Estrutura profissional

## 📈 Próximos Passos

- Conectar a banco de dados reais
- Adicionar mais tipos de gráficos
- Implementar machine learning
- Criar interface web

## 🤝 Contribuições

Sinta-se à vontade para:
- Adicionar novas funcionalidades
- Melhorar a documentação
- Reportar issues
- Fazer pull requests

---

**Desenvolvido com ❤️ em C#**
