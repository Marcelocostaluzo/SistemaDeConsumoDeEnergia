# Sistema de Consumo de Energia

Aplicativo de console em C# que estima quanto custa, por mês, manter um aparelho elétrico ligado. Os valores de tarifa e impostos são os da Equatorial Maranhão (São Luís - MA).

> **Versão 0.2:** o cálculo da versão 0.1 foi mantido. O código agora está organizado em pastas, com validação de entrada, escolha de voltagem e de bandeira tarifária.

## Como funciona

O programa pede, nesta ordem:

1. Nome do aparelho
2. Voltagem (127 V ou 220 V)
3. Potência em watts (W)
4. Horas de uso por dia
5. Bandeira tarifária (menu)

Com isso ele:

1. Transforma a potência em consumo mensal (kWh/mês)
2. Calcula o custo da energia e soma o adicional da bandeira tarifária
3. Aplica os tributos (ICMS e PIS/COFINS) e mostra o custo estimado no mês

No final, pergunta se você quer calcular outro aparelho (S/N).

### Fórmulas

```
kWh/mês            = potência (W) × horas por dia × 30 / 1000
custo da energia   = kWh × tarifa
adicional bandeira = kWh × adicional por kWh
custo com tributos = (energia + bandeira) / (1 − ICMS − PIS/COFINS)
```

Os tributos já estão "por dentro" do preço e incidem também sobre a bandeira, por isso o cálculo é uma divisão e não uma soma de percentuais.

### Regras de validação

- Potência máxima por voltagem: 1.270 W em 127 V e 2.200 W em 220 V
- Horas de uso por dia: maiores que zero e até 24
- O nome não pode ser vazio
- Campos numéricos aceitam só números maiores que zero, com vírgula como separador decimal
- Se um dado for inválido, o programa pede de novo apenas aquele dado (a voltagem e a potência são pedidas juntas, porque o limite de potência depende da voltagem)
- A pergunta "Continuar [S/N]" só aceita S ou N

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

## Estrutura do projeto

```
SistemaDeConsumoDeEnergia/
├── Enums/        Bandeira, Voltagem, Unidade
├── Exceptions/   Erros de regra do aparelho (nome, potência, horas)
├── Helpers/      Leitura e validação de entradas, formatação e mensagens
├── Menus/        Telas: novo aparelho, voltagem, bandeira e exibição do resultado
├── Model/        Aparelho
├── Service/      Cálculo do custo (bandeira e tributos) e criação do aparelho
└── Program.cs    Ponto de entrada
```

## Como executar

Na pasta raiz do repositório. O projeto usa `net11.0`, então é preciso um SDK do .NET compatível:

```bash
dotnet run --project SistemaDeConsumoDeEnergia
```

## Situação da versão 0.2

### Implementado

- [x] Entrada validada de nome, voltagem, potência (W) e horas de uso
- [x] Escolha da voltagem e da bandeira tarifária por menu
- [x] Conversão de potência para kWh/mês
- [x] Custo com tarifa e adicional de bandeira
- [x] Custo com ICMS e PIS/COFINS
- [x] Tabela de resultado com voltagem, potência, horas, kWh, bandeira e custo
- [x] Exceções próprias para as regras do aparelho, com uma classe base
- [x] Código separado em pastas, com um commit por etapa

### Limitações conhecidas

- Os limites de potência por voltagem podem recusar aparelhos de consumo maior (chuveiro elétrico, por exemplo)
- A voltagem é usada só na validação, não entra no cálculo
- Mês fixo de 30 dias
- A potência da etiqueta é a **máxima**, então o resultado tende a ser um teto do consumo real (aparelhos com compressor, como geladeira e ar-condicionado, usam menos que isso na média)
- Não inclui a COSIP (iluminação pública) nem outros itens da fatura
- Tarifa, alíquotas e bandeiras estão como constantes no código, sem data de vigência
- Um aparelho por vez: não há lista nem histórico

### Próximos passos

- [ ] Mover o cálculo do custo, que hoje está no menu de exibição, para o service
- [ ] Deixar os `catch` das exceções mais específicos
- [ ] Conversores de potência para aparelhos sem dado em watts (kWh/mês, kWh/ano, volts e amperes)
- [ ] Lista de equipamentos com horas e bandeira editáveis, e total da casa
- [ ] Relatório de cenários (horas de uso × bandeira) para o mesmo aparelho
- [ ] Testes automatizados com os exemplos acima

## Aviso

Os valores são **estimativas**. O consumo real depende de como o aparelho é usado, e a fatura inclui itens que este sistema ainda não calcula.