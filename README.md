# Sistema de Consumo de Energia

Aplicativo de console em C# que estima quanto custa, por mês, manter um aparelho elétrico ligado. Os valores de tarifa e impostos são os da Equatorial Maranhão (São Luís - MA).

> **Versão 0.3.0:** agora o programa tem um menu principal, uma lista de aparelhos cadastrados (com busca e listagem) e uma estimativa de custo que usa um *record* de análise. O cálculo das versões anteriores foi mantido.

## Como funciona

O menu principal tem estas opções:

| Opção | O que faz |
|---|---|
| Novo aparelho | Cadastra um aparelho com nome, voltagem (127 V ou 220 V) e potência em watts (W) |
| Estimar custo | Escolhe um aparelho pelo nome, pede as horas de uso por dia e a bandeira tarifária, e mostra a análise de consumo |
| Buscar aparelho | Busca por nome exato ou por um trecho do nome (sem diferenciar maiúsculas de minúsculas) |
| Listar aparelhos | Mostra todos os aparelhos cadastrados |
| Remover aparelho | Ainda não implementado |
| Sair | Encerra o programa |

Os aparelhos ficam **só na memória**: ao fechar o programa, a lista é perdida.

### O cálculo da estimativa

1. Transforma a potência em consumo mensal (kWh/mês)
2. Calcula o custo da energia e soma o adicional da bandeira tarifária
3. Aplica os tributos (ICMS e PIS/COFINS) e mostra o custo estimado no mês

#### Fórmulas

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
- Se um dado for inválido, o programa pede de novo o dado (a voltagem e a potência são pedidas juntas, porque o limite de potência depende da voltagem)
- A voltagem e a bandeira são escolhidas por menu, e opções fora da lista são recusadas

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
├── Exceptions/   Erros de regra do aparelho e do registro
├── Helpers/      Leitura e validação de entradas, formatação e mensagens
├── Menus/        Telas: menu principal, novo aparelho, estimar custo, busca, lista e exibição
├── Model/        Aparelho, AnaliseConsumo (record) e RegistroAparelho (lista)
├── Service/      Cálculo do custo (bandeira e tributos), análise de consumo e criação do aparelho
└── Program.cs    Ponto de entrada
```

### Como as peças se relacionam

- **`Aparelho`** é o equipamento em si: nome, voltagem e potência.
- **`AnaliseConsumo`** é um *record* imutável com o resultado de uma estimativa (aparelho, horas, bandeira, kWh, custo e data). Funciona como uma "foto" do cálculo naquele momento.
- **`AnalisarConsumo`** (service) recebe o aparelho, as horas e a bandeira, faz o cálculo e devolve a análise. Os menus só pedem os dados e exibem o resultado.
- **`RegistroAparelho`** guarda a lista de aparelhos e oferece busca e remoção. Ele é criado no `Main` e passado como parâmetro para os menus.

## Como executar

Na pasta raiz do repositório. O projeto usa `net11.0`, então é preciso um SDK do .NET compatível:

```bash
dotnet run --project SistemaDeConsumoDeEnergia
```

## Situação da versão 0.3.0

### Implementado

- [x] Menu principal com cadastro, estimativa, busca e listagem
- [x] Entrada validada de nome, voltagem, potência (W) e horas de uso
- [x] Escolha da voltagem e da bandeira tarifária por menu
- [x] Conversão de potência para kWh/mês
- [x] Custo com tarifa, adicional de bandeira, ICMS e PIS/COFINS
- [x] Lista de aparelhos em memória, com busca por nome e por trecho
- [x] Record `AnaliseConsumo` e service que o cria
- [x] Exceções próprias para as regras do aparelho e do registro
- [x] Código separado em pastas, com um commit por etapa

### Problemas conhecidos (a corrigir)

- As horas de uso só são validadas depois de escolher a bandeira
- É possível cadastrar dois aparelhos com o mesmo nome, e a busca e a estimativa usam sempre o primeiro
- A busca e a estimativa usam sempre o primeiro

### Problemas conhecidos (corrigidos)

- A busca por trecho mostra "não encontrado" quando nenhum aparelho combina
- Não é possível cadastrar dois aparelhos com o mesmo nome

### Limitações

- Os dados somem ao fechar o programa
- A análise de consumo é exibida, mas não é guardada: não há histórico
- A opção "Remover aparelho" ainda não existe no menu
- Os limites de potência por voltagem podem recusar aparelhos de consumo maior (chuveiro elétrico, por exemplo)
- A voltagem é usada só na validação, não entra no cálculo
- Mês fixo de 30 dias
- A potência da etiqueta é a **máxima**, então o resultado tende a ser um teto do consumo real (aparelhos com compressor, como geladeira e ar-condicionado, usam menos que isso na média)
- Não inclui a COSIP (iluminação pública) nem outros itens da fatura
- Tarifa, alíquotas e bandeiras estão como constantes no código, sem data de vigência

### Próximos passos

- [ ] Corrigir os problemas conhecidos acima
- [ ] Implementar a remoção de aparelhos
- [ ] Guardar as análises em uma segunda lista, para ter um histórico
- [ ] Conversores de potência para aparelhos sem dado em watts (kWh/mês, kWh/ano, volts e amperes)
- [ ] Relatório de cenários (horas de uso × bandeira) para o mesmo aparelho
- [ ] Salvar e carregar os dados em arquivo JSON
- [ ] Testes automatizados com os exemplos acima

## Aviso

Os valores são **estimativas**. O consumo real depende de como o aparelho é usado, e a fatura inclui itens que este sistema ainda não calcula.

## Licença

Distribuído sob a licença MIT. Veja o arquivo `LICENSE.txt`.