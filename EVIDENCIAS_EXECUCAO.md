# Evidências de Execução

> Rode `dotnet run` na pasta `PrevisaoSafra` e **tire um print do terminal** para anexar à
> entrega. Abaixo está a **saída representativa** esperada (os valores numéricos variam de
> forma sazonal/aleatória controlada por seed, mas o formato é exatamente este).

## Como gerar o print

```bash
cd PrevisaoSafra
dotnet run
```

No Windows, capture com a tecla **PrtScn** ou a ferramenta **Recorte (Win+Shift+S)**.
Para salvar a saída em arquivo de texto como evidência adicional:

```bash
dotnet run > evidencia_saida.txt
```

## Saída esperada (representativa)

```
============================================================
   PREVISÃO DE SAFRA - Dados Orbitais + Clima Histórico
   Global Solution | Indústria Espacial
   Execução: 01/06/2026 14:30:12
============================================================

[INFO  14:30:12] Processando 'Fazenda Boa Vista - Gleba A' (Soja, 120 ha)...
[INFO  14:30:12] Coleta concluída para 'Fazenda Boa Vista - Gleba A': 123 dia(s), 123 leitura(s) NDVI e 123 de chuva.
   -> [Modelo-NDVI] Fazenda Boa Vista - Gleba A (Soja): 2.34 t/ha | total 280.8 t | confiança 83%
   -> [Modelo-Orbital+Clima] Fazenda Boa Vista - Gleba A (Soja): 2.10 t/ha | total 252.0 t | confiança 89%

[INFO  14:30:12] Processando 'Sítio Aurora - Talhão 3' (Cafe, 35 ha)...
[INFO  14:30:12] Coleta concluída para 'Sítio Aurora - Talhão 3': 123 dia(s), 123 leitura(s) NDVI e 123 de chuva.
   -> [Modelo-NDVI] Sítio Aurora - Talhão 3 (Cafe): 1.32 t/ha | total 46.2 t | confiança 82%
   -> [Modelo-Orbital+Clima] Sítio Aurora - Talhão 3 (Cafe): 1.19 t/ha | total 41.7 t | confiança 88%

[INFO  14:30:12] Processando 'Agro Horizonte - Pivô Central' (Milho, 200 ha)...
[INFO  14:30:12] Coleta concluída para 'Agro Horizonte - Pivô Central': 123 dia(s), 123 leitura(s) NDVI e 123 de chuva.
   -> [Modelo-NDVI] Agro Horizonte - Pivô Central (Milho): 4.05 t/ha | total 810.0 t | confiança 84%
   -> [Modelo-Orbital+Clima] Agro Horizonte - Pivô Central (Milho): 3.71 t/ha | total 742.0 t | confiança 90%

--- Demonstração de robustez (tratamento de exceções) ---
[ERRO  14:30:12] Capturado com segurança: Dados insuficientes para previsão: 0 leitura(s) disponível(is), mínimo exigido é 3.

================== RESUMO DAS PREVISÕES ====================
Total de previsões geradas: 6
Produção total estimada (todos os modelos): 2172.7 t
Previsão de maior confiança: [Modelo-Orbital+Clima] Agro Horizonte - Pivô Central (Milho): 3.71 t/ha | total 742.0 t | confiança 90%
===========================================================
```

## O que esta execução comprova

- **Coleta por data** funcionando (123 dias do ciclo, 01/10/2025 → 31/01/2026).
- **Polimorfismo**: dois modelos diferentes rodando sobre o mesmo talhão.
- **Tratamento de exceções**: o talhão sem dados gera erro tratado, sem derrubar o programa.
- **Injeção de dependência**: logger, repositório e previsores resolvidos pelo `Container`.
```
