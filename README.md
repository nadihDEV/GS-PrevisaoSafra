# 🛰️ Previsão de Safra — Dados Orbitais + Clima Histórico

Projeto .NET 8 (Console) para a **Global Solution — Indústria Espacial**.

## 🎯 Motivação

Pequenos produtores e seguradoras agrícolas tomam decisões de plantio, crédito e cobertura
com base em estimativas imprecisas de colheita. Imagens de satélite e séries climáticas já
existem de forma aberta (Sentinel-2/Copernicus, INMET, NASA POWER), mas raramente chegam ao
produtor de forma útil.

Esta solução **cruza dados orbitais (índice de vegetação NDVI) com o histórico climático
(precipitação)** ao longo do ciclo da cultura para estimar a **produtividade (t/ha)** e a
**produção total** de cada talhão, com um indicador de confiança. O resultado apoia:

- **Produtores** → quando irrigar/adubar e expectativa de colheita;
- **Seguradoras** → precificação de risco e detecção precoce de quebra de safra.

## 🌌 Como se integra ao tema da Global Solution

| Eixo do tema | Como o projeto se conecta |
|---|---|
| Dados orbitais / satélites | NDVI simulado a partir de constelação tipo Sentinel-2 |
| Monitoramento & clima | Estação climática (precipitação) compõe o histórico |
| Agricultura | Estimativa de produtividade por cultura e talhão |
| Sustentabilidade | Uso eficiente de água/insumo a partir do vigor da lavoura |
| Soluções para problemas reais | Apoio a pequenos produtores e seguradoras |

A simulação de dados é **plugável**: a interface `FonteDeDados` permite trocar o gerador
por leitura real de APIs (Copernicus/NASA) sem alterar as regras de previsão.

## 🧩 Arquitetura e requisitos atendidos

```
PrevisaoSafra/
├── Program.cs                  # Composition root + cenário de execução
├── Dominio/
│   ├── Estruturas.cs           # structs Coordenada e Medicao
│   ├── FonteDeDados.cs         # classe ABSTRATA + herança (Satelite, EstacaoClimatica)
│   ├── Talhao.cs               # classe PARTIAL (estado) + enum Cultura
│   ├── Talhao.Calculo.cs       # classe PARTIAL (cálculos por data)
│   └── PrevisaoResultado.cs    # resultado + classe ESTÁTICA CalculadoraAgronomica
├── Servicos/
│   ├── Interfaces.cs           # ILogger, IRepositorio<T>, IPrevisorSafra
│   ├── Previsores.cs           # PrevisorBase (abstrata) + 2 modelos (polimorfismo)
│   └── ColetaService.cs        # coleta dia a dia (DateTime)
├── Infra/
│   └── Infraestrutura.cs       # ConsoleLogger, Repositório em memória, Container (DI)
└── Excecoes/
    └── ExcecoesDominio.cs      # hierarquia de exceções específicas
```

| Requisito | Onde |
|---|---|
| **POO — classes pública/estática/privada** | `Talhao` (pública), `CalculadoraAgronomica` (estática), campos privados `_historico*`, `_rng` |
| **Herança** | `Satelite` e `EstacaoClimatica` herdam de `FonteDeDados` |
| **Polimorfismo** | `Coletar()` sobrescrito; modelos `PrevisorNdvi` / `PrevisorOrbitalClimatico` |
| **Abstração** | `FonteDeDados` e `PrevisorBase` (classes abstratas) |
| **Interfaces + Injeção de Dependência** | `ILogger`, `IRepositorio<T>`, `IPrevisorSafra` injetados via `Container` |
| **Métodos / fluxo / DateTime** | `ColetaService.ColetarPeriodo`, filtros `NdviNoPeriodo`, varredura por dia |
| **Tratamento de exceções** | `try/catch` específicos no `Program`; hierarquia em `Excecoes/` |
| **Structs** | `Coordenada`, `Medicao` |
| **Partial** | `Talhao` dividida em 2 arquivos |

## ▶️ Como executar

Pré-requisito: [.NET SDK 8.0+](https://dotnet.microsoft.com/download).

```bash
cd PrevisaoSafra
dotnet run
```

Para gerar o binário:

```bash
dotnet build -c Release
```

## 🧪 Modelo de previsão (resumo)

```
produtividade = potencial_da_cultura × fator_vigor(NDVI) × fator_hidrico(chuva)
```

- `fator_vigor`: deriva do NDVI médio no ciclo (0 a 1);
- `fator_hidrico`: penaliza seca e excesso de chuva frente ao ideal da cultura;
- `confiança`: maior no modelo combinado (orbital + clima).

> Os dados são **simulados de forma sazonal e realista** (seed fixa por talhão) para que a
> execução seja reproduzível e independa de rede. Em produção, basta implementar `Coletar()`
> consumindo APIs reais.