# Diagrama de Fluxo — Previsão de Safra

## Fluxo de execução

```mermaid
flowchart TD
    A([Início - Program.Main]) --> B[Composition Root: injeta<br/>ILogger, Repositorio, Previsores]
    B --> C[Cria talhões + Satélite + Estação]
    C --> D{Para cada talhão}
    D --> E[ColetaService: coleta NDVI e chuva<br/>dia a dia no ciclo - DateTime]
    E --> F{Para cada modelo<br/>de previsão}
    F --> G[Valida dados<br/>quantidade e período]
    G -->|dados OK| H[Calcula produtividade<br/>NDVI x clima]
    G -->|insuficiente| X[[Exceção capturada<br/>sistema não quebra]]
    H --> I[Armazena resultado<br/>no Repositório]
    I --> F
    F -->|fim modelos| D
    D -->|fim talhões| J[Demonstra tratamento de erro]
    J --> K[Resumo das previsões]
    K --> L([Fim])
    X --> F
```

## Diagrama de classes (POO)

```mermaid
classDiagram
    class FonteDeDados {
        <<abstract>>
        +string Id
        +string Nome
        +Coordenada Local
        #Variar(base, amp) double
        +Coletar(data)* Medicao
    }
    class Satelite
    class EstacaoClimatica
    FonteDeDados <|-- Satelite
    FonteDeDados <|-- EstacaoClimatica

    class IPrevisorSafra {
        <<interface>>
        +Prever(talhao, ini, fim) PrevisaoResultado
    }
    class PrevisorBase {
        <<abstract>>
    }
    IPrevisorSafra <|.. PrevisorBase
    PrevisorBase <|-- PrevisorNdvi
    PrevisorBase <|-- PrevisorOrbitalClimatico

    class Talhao {
        <<partial>>
        +HistoricoNdvi
        +NdviMedio(ini, fim)
    }
    class CalculadoraAgronomica {
        <<static>>
    }
    class Container {
        +ILogger Logger
        +IRepositorio Repositorio
        +Previsores
    }
    Talhao --> Medicao
    Talhao --> Coordenada
    Container --> IPrevisorSafra
```
