# Estimativa de imagens .NET menores em Azure e AWS

**Referência:** preços públicos consultados em 4 de dezembro de 2026, em USD, para regiões do leste dos EUA. A arquitetura, o contrato e a região podem alterar os valores. As contas abaixo são cenários ilustrativos, não uma previsão da fatura do Engineering Lab.

## O que foi medido

Construí localmente a imagem Linux ARM64 do participante usando o Dockerfile original. Suas oito camadas OCI totalizaram **113.739.605 bytes comprimidos**, cerca de **108,47 MiB**. O contêiner passou em uma verificação local de saúde, liquidação, repetição, conflito e extrato. [Camadas](cloud/evidence/original-oci.json) · [Verificação](cloud/evidence/original-check.json).

Tentei construir a imagem alternativa Native AOT, mas a restauração de pacotes Linux do NuGet foi interrompida repetidamente. **Não há medida válida da imagem AOT para comparar.** Os 86,28% do teste anterior referem-se às pastas publicadas no macOS, não ao tamanho de imagens Docker. [Log do build interrompido](cloud/evidence/aot-build-interrupted.log).

Em Docker com containerd, a medida local de disco pode incluir camadas comprimidas e dados descompactados; não a confunda com os bytes transferidos ou armazenados no registry. Para os exemplos a seguir, a diferença de tamanho é uma hipótese explícita.

## Cenário de download: economia hipotética de 50 MiB

Suponha que uma nova imagem economize **50 MiB de camadas comprimidas efetivamente baixadas** por inicialização, sem cache e mantendo a mesma funcionalidade:

| Inicializações com download completo | Dados que deixariam de ser transferidos |
|---:|---:|
| 1.000 | 48,83 GiB |
| 10.000 | 488,28 GiB |

Com vazão efetiva constante de 100 Mb/s, transferir 50 MiB leva cerca de **4,2 segundos**. Isso é apenas o componente ideal de transmissão: cache, camadas baixadas em paralelo, extração, carga do registry e inicialização da aplicação mudam o resultado. A [Microsoft](https://learn.microsoft.com/en-us/azure/container-apps/cold-start) inclui download da imagem, provisionamento e inicialização entre as etapas de cold start.

### AWS ECR

A AWS informa que a transferência do ECR para serviços na **mesma região** é gratuita. Assim, os 488,28 GiB evitados não gerariam automaticamente economia de transferência ECR nesse caso. NAT Gateway ou endpoints privados podem ter cobranças próprias, dependendo da rota. Para uma saída entre regiões cobrada a uma tarifa ilustrativa de **US$ 0,09 por GB**, usada em exemplo da AWS, o mesmo volume representaria aproximadamente **US$ 43,95** a menos em um lado cobrado, antes de outras condições e cobranças. [Preços ECR](https://aws.amazon.com/ecr/pricing/) · [Rede EKS e acesso ao ECR](https://docs.aws.amazon.com/eks/latest/best-practices/cost-opt-networking.html).

Para armazenamento, usando **US$ 0,10 por GB/mês** como no exemplo da AWS, economizar 50 MiB em uma camada única retida por um mês representa apenas cerca de **US$ 0,005/mês**. Mesmo 20 camadas diferentes com essa economia, todas efetivamente únicas e sem reaproveitamento, dariam cerca de **US$ 0,10/mês**. Layers compartilhadas entre versões não devem ser multiplicadas como se fossem cópias independentes. [Preços ECR](https://aws.amazon.com/ecr/pricing/).

O Fargate cobra desde o início do download da imagem, mas aplica um mínimo de um minuto para tarefas Linux. Com 10.000 inicializações, 4,2 segundos efetivamente faturáveis a menos em cada uma e uma tarefa de 0,5 vCPU/1 GiB nas tarifas do exemplo abaixo, a redução seria de aproximadamente **US$ 0,29/mês**. É um cenário matemático: cache, mínimo de cobrança, duração real da tarefa e sobreposição das etapas podem reduzir ou eliminar essa economia. [Preços Fargate](https://aws.amazon.com/fargate/pricing/).

### Azure

O Azure Container Registry inclui armazenamento no preço do plano: Basic 10 GiB, Standard 100 GiB e Premium 500 GiB. Se o registry continuar dentro da franquia e no mesmo plano, uma redução de armazenamento pode não alterar a cobrança; acima dela, ou ao mudar justificadamente de plano, pode haver economia. O plano também determina capacidades e throughput. [SKUs do ACR](https://learn.microsoft.com/en-us/azure/container-registry/container-registry-skus).

## Cenário de redução de CPU e memória

Esta é uma **segunda hipótese**, independente do tamanho da imagem: suponha que testes sob carga comprovem que é seguro reduzir cada réplica de **0,5 vCPU e 1 GiB para 0,25 vCPU e 0,5 GiB**, mantendo a mesma quantidade de réplicas e o mesmo nível de serviço. Assuma 10 réplicas ativas 730 horas por mês, preços sob demanda, sem descontos, impostos, rede, armazenamento ou pedidos. Em Azure, suponha que as franquias gratuitas da assinatura já tenham sido consumidas.

| Serviço e preço de referência | Antes | Depois | Economia mensal hipotética |
|---|---:|---:|---:|
| AWS Fargate, Linux x86, N. Virginia | US$ 180,20 | US$ 90,10 | **US$ 90,10** |
| Azure Container Apps Consumption ativo, East US | US$ 394,20 | US$ 197,10 | **US$ 197,10** |

Para Fargate, usei US$ 0,04048 por vCPU-hora e US$ 0,004445 por GiB-hora do [exemplo oficial da AWS](https://docs.aws.amazon.com/solutions/latest/prebid-server-deployment-on-aws/cost1.html). Para Azure, usei US$ 0,000024 por vCPU-segundo ativo e US$ 0,000003 por GiB-segundo ativo, consultados na [API pública de preços Azure para East US](https://prices.azure.com/api/retail/prices?%24filter=serviceName%20eq%20%27Azure%20Container%20Apps%27%20and%20armRegionName%20eq%20%27eastus%27). O Container Apps Consumption exige combinações específicas de CPU e memória, incluindo as duas acima. [Combinações suportadas](https://learn.microsoft.com/en-us/azure/container-apps/containers).

**Atenção à interpretação:** a economia da tabela vem de contratar metade de CPU e RAM, não do tamanho da imagem em si. Não medi CPU, RAM, vazão nem latência do participante em carga; não há evidência de que ele possa usar essa configuração menor. Serviços, planos, franquias e descontos diferem; a tabela não é uma comparação completa entre fornecedores.

## O que fazer no Engineering Lab

1. Gerar imagens equivalentes convencionais e AOT para a arquitetura do destino, publicar em um registry de teste e medir as camadas comprimidas e o efeito do cache.
2. Executar a jornada Pix e testes de carga, registrando memória de pico, CPU, throughput, latência e tempo até a aplicação ficar pronta.
3. Só estimar economia de computação depois de confirmar se é possível reduzir a alocação ou a quantidade de nós sem perder capacidade.
4. Comparar o custo de implantação, operação, manutenção e testes do AOT ou de uma reescrita Zero com a economia mensal.

A imagem local medida é ARM64. Segundo a documentação consultada, Azure Container Apps exige imagens `linux/amd64`, enquanto ECS/Fargate suporta Linux x86-64 e ARM64. Seria necessário produzir e testar a variante certa para cada destino. [Azure Container Apps](https://learn.microsoft.com/en-us/azure/container-apps/containers) · [AWS ECS/Fargate](https://docs.aws.amazon.com/AmazonECS/latest/developerguide/fargate-tasks-services.html).
