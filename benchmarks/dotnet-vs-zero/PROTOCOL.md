# Protocolo: .NET e Zero C#

Registrado antes dos builds e das medições em 4 de dezembro de 2026.

## Decisão e hipótese

Avaliar se o Zero C# é uma alternativa ao build do Engineering Lab e quanto pode reduzir um executável mínimo. A hipótese é que, para um mesmo programa simples e funcional, o executável Zero seja pelo menos 10% menor que o Native AOT oficial do .NET. Uma diferença menor que 10% em qualquer direção fica dentro da tolerância apenas para o tamanho desse exemplo; uma diferença acima de 10% na direção oposta contradiz a hipótese. Não inferir equivalência de recursos nem resultados para aplicações maiores.

## Casos e controles

1. Compilar a solução real do Engineering Lab em Release com o SDK .NET exigido pelo projeto e executar testes de domínio que dispensam serviços externos. Publicar o participante com o .NET convencional e tentar Native AOT; registrar sucesso, erros e alertas.
2. Usar o mesmo `Program.cs` C# mínimo, com a mesma mensagem, em .NET convencional, Native AOT e Zero C#. Compilar para o mesmo sistema e arquitetura, em Release, com ferramentas e versões registradas. Para Zero, usar o SDK publicado correspondente ao fork e identificar qualquer diferença em relação ao commit clonado.
3. Verificar a saída e o código de retorno de cada programa. Não comparar tamanhos de programas que falhem nesse requisito. Verificar as dependências nativas quando as ferramentas permitirem. Investigar a compatibilidade do projeto real com as bibliotecas e o modelo de memória do Zero.

## Métricas e limites

- Principal: tamanho lógico em bytes dos arquivos necessários à distribuição. Para executáveis autocontidos, mostrar também o tamanho do executável; para o modo dependente de framework, mostrar a pasta publicada e explicitar que o runtime compartilhado não está incluído. Excluir símbolos de depuração da distribuição, registrando essa escolha. Identificar bibliotecas do sistema não incluídas.
- Registrar os comandos, versões, commits, retornos, alertas, saída e tamanhos. Uma medição por configuração é suficiente para tamanhos estáticos, com verificação do arquivo produzido. Tempos de build e desempenho de execução não são o objetivo principal; não tirar conclusões de desempenho sem medições apropriadas.
- O resultado do programa mínimo não prova que o aplicativo Pix inteiro possa ser portado nem que preserve comportamento, segurança ou dependências. A compatibilidade real depende de compilar e testar o aplicativo completo.
- Parar se faltar SDK, ferramenta de compilação ou acesso a dependências, e registrar os erros em vez de estimar resultados. O trabalho está limitado a cópias temporárias, downloads e testes locais; não alterar o projeto remoto nem serviços de terceiros.

## Diagnóstico adicional do domínio

Depois da primeira tentativa de compilar o domínio com Zero, que manteve os imports implícitos do projeto e falhou, será feita uma segunda tentativa apenas diagnóstica: desabilitar os imports automáticos, adicionar `global using System` em um arquivo separado e manter `Payments.cs` exatamente como está. O objetivo é distinguir erros causados pelos imports automáticos de erros no próprio código. Esta tentativa não serve para medir tamanho nem demonstra compatibilidade do aplicativo inteiro.

## Segunda comparação: exemplo do fork

Antes dessa rodada, fica registrado que o arquivo `samples/Hello.cs` será compilado sem mudanças nas duas opções: com o código `zerocore/` e `lib/` do commit clonado do fork, usando o bflat publicado na versão 0.18.0 como ferramenta, e com o Native AOT oficial do .NET 10. O binário Zero será produzido pelas etapas de compilação e link do próprio repositório. Aplicam-se o mesmo controle de plataforma, conferência de saída, métrica de bytes sem símbolos e critério de 10% definidos acima. Essa rodada mede outro programa mínimo; não altera nem substitui os resultados anteriores.

Após a comparação principal, as versões .NET dependente de framework e autocontida do mesmo exemplo serão medidas como referências descritivas adicionais. A primeira depende de um runtime externo e não pode ser comparada como distribuição autocontida.
