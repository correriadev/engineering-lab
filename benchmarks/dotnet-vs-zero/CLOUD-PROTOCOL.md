# Protocolo: imagens do participante Pix

Registrado antes da construção das imagens em 4 de dezembro de 2026. A hipótese é que uma imagem Linux ARM64 do participante com Native AOT adaptado e base `runtime-deps:10.0` será pelo menos 10% menor que a imagem convencional produzida pelo Dockerfile original, que usa `aspnet:10.0`. A mudança combina AOT, adaptação JSON e base da imagem: não atribuir o resultado a um único fator.

Construir ambas a partir do mesmo commit do Engineering Lab e medir o tamanho lógico da imagem local informado por `docker image inspect`. Conferir que ambas iniciam e respondem às mesmas verificações HTTP com bancos SQLite descartáveis. A exigência mínima é igualdade dos resultados nos casos testados; caso contrário, a comparação funcional é inconclusiva. A medida local não é o tamanho comprimido das camadas no registry. Não extrapolar para outras arquiteturas ou para o Pix inteiro.

**Esclarecimento antes da conclusão do build AOT:** neste Docker com armazenamento containerd, o tamanho em `inspect` inclui conteúdo e dados descompactados locais; ele não representa apenas os bytes lógicos da imagem. Além dessa medida original, registrar a soma dos tamanhos das camadas comprimidas nos manifestos OCI exportados e identificar camadas comuns entre as duas imagens. Essa medida aproxima o conteúdo a transferir sem cache, sem presumir uma cobrança de rede específica.

Diferença acima de 10% a favor do AOT satisfaz a hipótese de tamanho; acima de 10% em sentido contrário a contradiz; diferença dentro de 10% fica na tolerância apenas para esta imagem local e configuração. Interromper e registrar falhas se faltarem compilador, imagem base, rede ou infraestrutura. O orçamento é limitado a imagens e contêineres locais descartáveis e aos downloads necessários; não publicar imagens em registries nem operar recursos cloud.

## Resultado

A imagem convencional foi construída e passou em uma verificação local com saúde, liquidação, repetição, conflito e extrato. O manifesto OCI registrou 113.739.605 bytes em oito camadas comprimidas para Linux ARM64. A imagem AOT não foi concluída: a restauração NuGet interrompeu repetidamente o download das dependências Linux. Portanto, a comparação de tamanho entre as duas imagens é **inconclusiva**. O teste anterior em macOS mediu arquivos publicados, não uma imagem de contêiner. [Evidências](cloud/evidence/).
