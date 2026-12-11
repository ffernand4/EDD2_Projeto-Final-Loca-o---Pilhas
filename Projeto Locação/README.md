# 11_30 - Projeto Locação

Projeto Locação (Final) — C# Console Application (.NET 8).

## Estruturas de dados
- `Queue<Equipamento>` em cada tipo: mantém a ordem de disponibilidade. Equipamentos devolvidos sem avaria entram no final da fila.
- `Stack<Equipamento>` em cada contrato liberado: controla a ordem de devolução (LIFO).
- `Dictionary`: controla os tipos, patrimônios e contratos.


## Observação sobre a pilha
Os equipamentos são empilhados na ordem em que são retirados do estoque. Por isso, a devolução é solicitada na ordem inversa (último que saiu, primeiro que retorna), que é o comportamento esperado de uma pilha.
