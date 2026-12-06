# Como reproduzir

As medições do relatório usam macOS ARM64 com SDK .NET 10.0.404 e as ferramentas de linha de comando do Xcode. Outro sistema, arquitetura, SDK ou conjunto de bibliotecas produzirá tamanhos diferentes. Os builds precisam acessar o NuGet. Use cópias descartáveis dos dois repositórios e execute os comandos a seguir no Bash ou Zsh.

```bash
RUN_DIR="$(mktemp -d)"
git clone https://github.com/correriadev/engineering-lab.git "$RUN_DIR/lab"
git -C "$RUN_DIR/lab" checkout 6ff5d8b40b467231392e729da9d8b09e702640d3
git clone https://github.com/correriadev/zero-csharp.git "$RUN_DIR/zero-source"
git -C "$RUN_DIR/zero-source" checkout 27552f8eb38a54e038b660626530ac0fc9a12ffc

# BENCH_DIR é a pasta que contém este arquivo.
BENCH_DIR="/caminho/para/benchmarks/dotnet-vs-zero"
cp -R "$BENCH_DIR" "$RUN_DIR/bench"
export NUGET_PACKAGES="$RUN_DIR/packages"
dotnet --info
```

Configure `DOTNET_ROOT` para a pasta de instalação do SDK caso seu `dotnet` não esteja instalado em um local padrão. Os projetos do benchmark são copiados para `RUN_DIR`, para que seus diretórios `bin` e `obj` não alterem os arquivos de evidência.

## Mesmo programa do fork: quatro publicações

O primeiro comando baixa o SDK Zero e seu bflat para o cache temporário. Depois, o arquivo `Hello.cs` compartilhado pelas duas configurações .NET é substituído pela amostra original do fork, sem modificar a amostra.

```bash
dotnet publish "$RUN_DIR/bench/zero/Hello.csproj" -c Release \
  -p:ZeroTarget=osx-arm64 -o "$RUN_DIR/sdk-zero"
cp "$RUN_DIR/zero-source/samples/Hello.cs" "$RUN_DIR/bench/Hello.cs"

dotnet publish "$RUN_DIR/bench/dotnet/Hello.csproj" -c Release -r osx-arm64 \
  --self-contained false -o "$RUN_DIR/fdd"
dotnet publish "$RUN_DIR/bench/dotnet/Hello.csproj" -c Release -r osx-arm64 \
  --self-contained true -o "$RUN_DIR/selfcontained"
dotnet publish "$RUN_DIR/bench/dotnet/Hello.csproj" -c Release -r osx-arm64 \
  -p:PublishAot=true -o "$RUN_DIR/aot"

BFLAT_DIR="$NUGET_PACKAGES/zerocsharp.bflat.osx-arm64/0.18.0/tools/bflat"
(
  cd "$RUN_DIR/zero-source"
  BFLAT_DIR="$BFLAT_DIR" ./build.sh --native-mac-objects Hello
  MAC_OBJECTS_PREBUILT=1 BFLAT_DIR="$BFLAT_DIR" ./build.sh --mac Hello
)

python3 "$RUN_DIR/bench/measure_pair.py" 'Hello from zero-mode!' \
  "$RUN_DIR/aot/Hello" "$RUN_DIR/zero-source/bin/mac/Hello" \
  "$RUN_DIR/fdd/Hello" "$RUN_DIR/selfcontained/Hello"
```

O script verifica saída e código de retorno, registra hashes e soma os arquivos publicados. O diretório `.dSYM`, arquivos `.pdb` e `.dbg` são excluídos da distribuição medida. O executável dependente de framework precisa encontrar um runtime .NET 10 já instalado.

## Solução real, testes e participante

```bash
cd "$RUN_DIR/lab"
dotnet build engineering-lab.sln -c Release
dotnet test tests/Pix.Domain.Tests/Pix.Domain.Tests.csproj -c Release --no-build --no-restore
dotnet test tests/Pix.Fundamentals.Tests/Pix.Fundamentals.Tests.csproj -c Release --no-build --no-restore
dotnet test tests/Pix.Lessons.Core.Tests/Pix.Lessons.Core.Tests.csproj -c Release --no-build --no-restore
dotnet test tests/Pix.Lessons.Operations.Tests/Pix.Lessons.Operations.Tests.csproj -c Release --no-build --no-restore

dotnet publish src/Pix.Participant/Pix.Participant.csproj -c Release -r osx-arm64 \
  --self-contained false -p:DebugType=none -o "$RUN_DIR/participant-fdd"
dotnet publish src/Pix.Participant/Pix.Participant.csproj -c Release -r osx-arm64 \
  --self-contained true -p:DebugType=none -o "$RUN_DIR/participant-selfcontained"
dotnet publish src/Pix.Participant/Pix.Participant.csproj -c Release -r osx-arm64 \
  -p:PublishAot=true -p:DebugType=none -o "$RUN_DIR/participant-aot"

# DOTNET_ROOT precisa indicar a instalação do .NET que executa o modo dependente de framework.
python3 "$RUN_DIR/bench/check_participant.py" "$DOTNET_ROOT" \
  "$RUN_DIR/participant-fdd/Pix.Participant" "$RUN_DIR/participant-aot/Pix.Participant" \
  "$RUN_DIR/participant-selfcontained/Pix.Participant"
```

O último comando usa portas locais, bancos SQLite descartáveis e retorna código 1 se qualquer variante não passar. Na execução documentada, a versão AOT responde 500 e as outras duas passam. A investigação também repetiu a publicação AOT em uma cópia sem `bin` e `obj`, com o mesmo resultado.

Para repetir as duas tentativas Zero com o domínio original:

```bash
dotnet build "$RUN_DIR/bench/zero-domain/Pix.Domain.csproj" -c Release \
  -p:PixDomainSource="$RUN_DIR/lab/src/Pix.Domain/Payments.cs"
dotnet build "$RUN_DIR/bench/zero-domain-diagnostic/Pix.Domain.csproj" -c Release \
  -p:PixDomainSource="$RUN_DIR/lab/src/Pix.Domain/Payments.cs"
```

Ambas falharam na execução relatada; a segunda remove os imports implícitos e adiciona somente `global using System`, mantendo `Payments.cs` intacto. Esse diagnóstico não constitui uma tentativa de migração do laboratório inteiro.
