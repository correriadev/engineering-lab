# Inicialização de pods: .NET e Zero C#

Experimento realizado em 4 de dezembro de 2026. A comparação mede um serviço HTTP mínimo; não há, até o momento, uma implementação Zero funcionalmente equivalente ao participante Pix que permita medir esse produto.

## Resultado

Com as imagens já presentes no nó, o Kubernetes local levou uma mediana de **0,709 s** para observar o pod .NET como `Ready` e **0,690 s** para o pod Zero. Foram 20 observações de cada versão, em ordem alternada. A diferença entre as medianas foi de aproximadamente **19 ms** a favor do Zero. Esses números incluem a execução dos comandos cliente, a comunicação com a API, o agendamento, a partida do contêiner e a observação do readiness probe.

| Métrica | .NET 10 | Zero C# 0.18.0 |
|---|---:|---:|
| Mediana até `Ready` | 0,709 s | 0,690 s |
| Mínimo observado | 0,635 s | 0,631 s |
| Máximo observado | 1,527 s | 0,909 s |
| Inicializações medidas | 20 | 20 |
| Camadas compactadas da imagem | 79,68 MiB | 46,12 MiB |

A análise definida no protocolo usa a **mediana das diferenças pareadas**, de +9,7 ms (.NET menos Zero), com intervalo bootstrap percentil de 95% de −13,2 ms a +74,0 ms. Esse intervalo ficou dentro da tolerância ilustrativa, pré-definida, de ±250 ms: as duas opções ficaram equivalentes dentro dessa tolerância **neste experimento local**. Ele não estabelece equivalência para a aplicação Pix, para a nuvem ou para a cauda da distribuição. A diferença entre a mediana das diferenças pareadas e a diferença das medianas de cada grupo decorre da forma de agregação.

As duas versões passaram no controle de qualidade: HTTP 200 e corpo `{"status":"ok"}`. O namespace de teste foi removido ao final; não houve falhas nem reinicializações nos pods medidos.

## O que foi comparado

O mesmo arquivo C# implementa um servidor HTTP mínimo via libc, sem processamento Pix, acesso a banco ou ASP.NET. A versão de referência foi publicada como .NET 10 framework-dependent e executada em `mcr.microsoft.com/dotnet/runtime:10.0`. A candidata foi compilada com Zero C# para código nativo Linux ARM64 e executada em `mcr.microsoft.com/dotnet/runtime-deps:10.0`. Portanto, compilação, bibliotecas de execução e imagem variam juntas. O teste não mede o efeito isolado de um componente.

Ambiente: Rancher Desktop, Kubernetes `v1.37.2+k3s1`, Docker `29.9.2`, nó Linux ARM64 já ativo; SDK .NET `10.0.404`; `readinessProbe` HTTP com período de 1 s; `imagePullPolicy: IfNotPresent`. As imagens já estavam no nó antes das observações. A política de cache e o período do probe influenciam a medição. Segundo a [documentação do Kubernetes](https://kubernetes.io/docs/concepts/containers/images/), `IfNotPresent` evita o download quando a imagem já está presente.

O arquivo-fonte único usado nas duas versões tem SHA-256 `29af5b8bb7d98f4776a8fb009e80d0eb896e9d0301fc3660ad5d921efeb15841`.

## Se for necessário baixar as imagens

Para este serviço mínimo, a imagem Zero teve **42,1% menos bytes compactados** do que a .NET: 48.362.208 contra 83.550.479 bytes, uma diferença de 35.188.271 bytes. Elas têm cerca de 46,11 MiB em camadas comuns. Esses tamanhos incluem a base Linux e bibliotecas da imagem: a redução observada anteriormente no executável isolado não se transfere automaticamente para a imagem inteira.

O teste de pods acima **não mediu download**. A tabela abaixo é apenas um modelo aritmético da parcela de transferência com as duas imagens integralmente ausentes do nó, taxa efetiva constante e nenhum outro gargalo. Não é medição do Azure ou da AWS.

| Taxa efetiva de transferência | .NET, só transferência | Zero, só transferência | Diferença potencial |
|---|---:|---:|---:|
| 20 Mbps | 33,42 s | 19,35 s | 14,08 s |
| 100 Mbps | 6,68 s | 3,87 s | 2,82 s |
| 500 Mbps | 1,34 s | 0,77 s | 0,56 s |

Por exemplo, a 100 Mbps, **se** todas as demais etapas de cada pod somassem hipoteticamente 5 s e não se sobrepusessem à transferência, o modelo daria 11,68 s para .NET e 8,87 s para Zero. Os 5 s são uma hipótese, não um resultado deste teste; a extração e outras etapas podem diferir entre imagens.

O ganho real varia com camadas já armazenadas, concorrência, taxa efetiva, descompactação, provisionamento de nó, inicialização da aplicação e política de readiness. Camadas compartilhadas já presentes não precisam ser baixadas; um nó que já tenha a imagem inteira pode não ter ganho de transferência. A Microsoft também descreve cold start como combinação de obtenção da imagem, provisionamento e inicialização da aplicação na [documentação do Azure Container Apps](https://learn.microsoft.com/en-us/azure/container-apps/cold-start).

Um início mais rápido não reduz automaticamente o custo de uma VM que permanecerá ligada. No [AWS Fargate](https://aws.amazon.com/fargate/pricing/), o período cobrado começa no download da imagem e a cobrança de Linux tem mínimo de um minuto; logo, menos tempo de pull pode reduzir a duração cobrada, mas o mínimo e o arredondamento podem eliminar a diferença em tarefas curtas.

## Aplicação ao Engineer Lab e à nuvem

A imagem original do participante Pix medida na investigação anterior tinha 113.739.605 bytes, ou 108,47 MiB, em camadas compactadas para Linux ARM64. Não existe uma imagem Zero equivalente do participante; portanto, não há base para afirmar o tamanho dela nem o ganho de tempo ou custo em produção. O serviço mínimo deste teste não exercita regras Pix, SQLite, tratamento de erros nem as dependências do participante. A [investigação de causa raiz](CAUSA-RAIZ.md) detalha as incompatibilidades já observadas.

Para obter uma estimativa confiável em AKS ou EKS, comparar implementações funcionalmente equivalentes do participante em nós novos e em nós com cache, com a mesma arquitetura, recursos, probes e região de registry. Registrar separadamente criação/agendamento, obtenção da imagem, início do contêiner e momento em que o endpoint de prontidão representa capacidade real de atender requisições. Repetir e reportar p50 e p95 com amostra suficiente; medir também provisionamento de nós quando ele fizer parte do cenário de escala. O [guia da AWS sobre as métricas de inicialização do EKS](https://docs.aws.amazon.com/eks/latest/best-practices/kubernetes_upstream_slos.html) descreve uma métrica que exclui o tempo de image pull, portanto ela não pode ser confundida com o cold start completo.

Uma alternativa de menor incompatibilidade a investigar é o Native AOT do próprio .NET. A adaptação experimental anterior passou em 14 verificações de rotas no macOS, mas não validou toda a aplicação; não há medição equivalente de imagem ou de inicialização Linux nesta investigação.

## Evidência e reprodução

- [Protocolo registrado antes das medições](pod-start/PROTOCOLO.md).
- [Código comum](pod-start/Server.cs), [projeto .NET](pod-start/net/Server.csproj), [projeto Zero](pod-start/zero/Server.csproj) e [script de medição](pod-start/measure_pods.py).
- [Dados brutos dos pods, respostas HTTP, intervalos e exclusões](pod-start/evidence/pod-start.json); [camadas compactadas](pod-start/evidence/oci.json); logs de compilação e de criação de imagens na pasta `pod-start/evidence/`.
- O script usa especificamente o contexto local `rancher-desktop`, cria um namespace com nome exclusivo e solicita sua remoção ao final. A partir da pasta `pod-start/`, com o SDK e Docker configurados, os comandos são:

```sh
dotnet publish net/Server.csproj -c Release --self-contained false -o out/net
dotnet build zero/Server.csproj -c Release -p:ZeroTarget=linux-arm64 -o out/zero
docker build --platform linux/arm64 -f Dockerfile.net -t codex-pod-start-net:local .
docker build --platform linux/arm64 -f Dockerfile.zero -t codex-pod-start-zero:local .
POD_START_OUTPUT=evidence/pod-start-nova-execucao.json python3 measure_pods.py
```

Use apenas em um cluster de testes seguro. A variável no último comando preserva o arquivo de evidências original.
