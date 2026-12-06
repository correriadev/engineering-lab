# Protocolo: tempo até o pod ficar pronto

Registrado antes das medições comparativas de inicialização.

## Decisão e hipótese

Investigar se, em um nó já existente e com as imagens em cache, um serviço HTTP mínimo compilado com Zero chega ao estado Kubernetes `Ready` pelo menos 0,25 s antes da versão .NET. A hipótese é contrariada se o intervalo de incerteza ficar abaixo desse ganho. O limiar de 0,25 s é ilustrativo para este experimento, não um requisito de negócio.

## Comparação e controles

- Mesmo arquivo C# para as duas variantes, com servidor HTTP mínimo via libc, aceitando conexões TCP na porta 8080 e respondendo `200 {"status":"ok"}`. Não implementa Pix, SQLite, ASP.NET nem carga concorrente.
- Referência: .NET 10 framework-dependent na imagem oficial `dotnet/runtime:10.0`. Candidata: Zero C# 0.18.0 nativo Linux ARM64 na imagem oficial `dotnet/runtime-deps:10.0`. Ambas usam imagens de execução Linux relacionadas. Compilador, bibliotecas de execução e camadas da imagem variam juntos; não se pode atribuir a diferença a um só fator.
- Mesmo Kubernetes local do Rancher Desktop, mesmo nó ARM64 já ativo, política `IfNotPresent`, mesmas configurações, health check e recursos. As imagens estão presentes no nó antes das medições: não há download durante este teste.
- Uma observação é o tempo monotônico, no cliente, imediatamente antes de `kubectl create` até `kubectl wait --for=condition=Ready` retornar. Inclui a comunicação com a API, agendamento, inicialização e observação do probe; não inclui provisionar um nó nem baixar as imagens. `readinessProbe` HTTP a cada 1 s limita a resolução da observação.
- Uma execução de aquecimento por variante, depois 20 pares, alternando a ordem entre pares (.NET/Zero, Zero/.NET). Só um pod de medição ativo de cada vez. Preservar os valores e estados brutos, inclusive eventuais erros, e registrar quaisquer exclusões e desvios.

## Qualidade e análise

Antes da comparação, as duas imagens devem responder HTTP 200 com o mesmo corpo JSON. As medições exigem Ready sem reinicialização do contêiner. Uma violação torna a comparação inválida; não descartar silenciosamente falhas.

A métrica principal é a mediana, em segundos, das diferenças pareadas `.NET − Zero`. O intervalo bootstrap percentil de 95%, com 10.000 reamostragens de pares e semente fixa, resume a variabilidade desta amostra; não cobre diferenças entre regiões, nós, cargas ou provedores.

- **Melhor:** limite inferior do intervalo maior que +0,25 s.
- **Pior:** limite superior menor que −0,25 s.
- **Equivalente dentro do limiar ilustrativo:** intervalo inteiro entre −0,25 s e +0,25 s.
- **Inconclusivo:** qualquer outro resultado, dados insuficientes ou erro que invalide a comparação.

Também serão registrados tamanhos das camadas compactadas das imagens para ilustrar o efeito potencial de download, que depende de camadas ausentes, throughput e extração. Não converter esses tamanhos em tempo de nuvem como se fosse medição real.

## Limites e parada

Experimento local e reversível, sem criar recursos na nuvem, com namespace isolado e imagens temporárias próprias. Interromper em caso de falha de qualidade, falhas repetidas de pods, indisponibilidade do nó ou demora incompatível com um teste breve; preservar evidências e limpar apenas os recursos do experimento. O resultado não é estimativa confiável para o participante Pix nem para EKS, AKS ou Container Apps.
