# Sistema de Consumo de Energia

Aplicativo de console em C# que estima quanto custa, por mês, manter um aparelho elétrico ligado. Os valores de tarifa e impostos são os da Equatorial Maranhão (São Luís - MA).

> **Versão 0.1 (primeira versão):** todo o código está em um único `Program.cs`. Ela foi feita para validar o cálculo antes de dividir o projeto em pastas e classes.

## Como funciona

O programa pede três informações:

1. Nome do aparelho (texto)
2. Potência em watts (W)
3. Horas de uso por dia

Com isso ele:

1. Transforma a potência em consumo mensal (kWh/mês)
2. Calcula o custo da energia e soma o adicional da bandeira tarifária
3. Aplica os tributos (ICMS e PIS/COFINS) e mostra o custo estimado no mês

### Fórmulas

```
kWh/mês            = potência (W) × horas por dia × 30 / 1000
custo da energia   = kWh × tarifa
adicional bandeira = kWh × adicional por kWh
custo com tributos = (energia + bandeira) / (1 − ICMS − PIS/COFINS)
```

Os tributos já estão "por dentro" do preço e incidem também sobre a bandeira, por isso o cálculo é uma divisão e não uma soma de percentuais.

### Dados usados

| Dado | Valor | Observação |
|---|---|---|
| Tarifa residencial B1 (TE + TUSD) | R$ 0,8888 por kWh | Equatorial Maranhão, em vigor desde 28/08/2026 |
| ICMS | 23% | Alíquota geral do Maranhão |
| PIS/COFINS | 3,2% | **Estimativa**: o valor real muda todo mês e aparece na fatura |
| Bandeira verde | R$ 0,00 por kWh | |
| Bandeira amarela | R$ 0,01885 por kWh | R$ 1,885 a cada 100 kWh |
| Bandeira vermelha 1 | R$ 0,04463 por kWh | R$ 4,463 a cada 100 kWh |
| Bandeira vermelha 2 | R$ 0,07877 por kWh | R$ 7,877 a cada 100 kWh |

A tarifa é reajustada todo ano, em agosto, e a bandeira muda todo mês. Confira os valores atuais na ANEEL e na sua fatura.

### Exemplos para conferir o cálculo (bandeira verde)

| Aparelho | Potência | Horas/dia | kWh/mês | Custo estimado |
|---|---|---|---|---|
| Ventilador | 45 W | 4 | 5,4 kWh | R$ 6,50 |
| Notebook | 65 W | 10 | 19,5 kWh | R$ 23,48 |

## Como executar

Com o .NET instalado, na pasta do projeto:

```bash
dotnet run
```

## Situação da versão 0.1

### Implementado

- [x] Entrada de nome, potência (W) e horas de uso por dia
- [x] Conversão de potência para kWh/mês
- [x] Custo com tarifa e adicional de bandeira
- [x] Custo com ICMS e PIS/COFINS
- [x] Tabela de resultado formatada (W, kWh e R$)
- [x] Métodos de conversão de outras fontes de dado para potência (kWh/mês, kWh/ano, volts e amperes), ainda sem uso no menu

### Limitações conhecidas (a corrigir)

- A bandeira está fixa em **verde**: ainda não é escolhida pelo usuário
- Não há validação de entrada: texto, valores vazios, negativos ou horas acima de 24 fazem o programa falhar ou calcular errado
- `decimal.Parse` usa a cultura do computador: a vírgula pode ser lida errado fora do pt-BR
- Mês fixo de 30 dias
- A potência da etiqueta é a **máxima**, então o resultado tende a ser um teto do consumo real (aparelhos com compressor, como geladeira e ar-condicionado, usam menos que isso na média)
- Não inclui a COSIP (iluminação pública) nem outros itens da fatura
- Tarifa, alíquotas e bandeiras estão como constantes no código, sem data de vigência

### Próximos passos

- [ ] Validar as entradas e permitir escolher a bandeira
- [ ] Separar o código em pastas (Models, Services, Exceptions, UI)
- [ ] Usar os conversores de potência no menu (kWh/mês, kWh/ano, volts e amperes)
- [ ] Lista de equipamentos com horas e bandeira editáveis, e total da casa
- [ ] Relatório de cenários (horas de uso × bandeira) para o mesmo aparelho
- [ ] Testes automatizados com os exemplos acima

## Aviso

Os valores são **estimativas**. O consumo real depende de como o aparelho é usado, e a fatura inclui itens que este sistema ainda não calcula.