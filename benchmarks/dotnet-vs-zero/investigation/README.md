# Reprodução da investigação

Os exemplos são provas temporárias para macOS ARM64. Comece pelo preparo descrito em [REPRODUCE.md](../REPRODUCE.md), que define `RUN_DIR`, copia esta pasta para `RUN_DIR/bench`, clona os commits examinados e configura `NUGET_PACKAGES`. Use .NET SDK 10.0.404 e configure `DOTNET_ROOT` para a instalação do SDK. Os testes HTTP iniciam processos em loopback e usam arquivos SQLite descartáveis.

## Pacote SQLite e referência direta

Depois de restaurar ou compilar o laboratório, o pacote de SQLite estará no cache configurado:

```bash
dotnet build "$RUN_DIR/bench/investigation/sqlite-package/SqlitePackage.csproj" -c Release \
  -p:ZeroTarget=osx-arm64

dotnet build "$RUN_DIR/bench/investigation/sqlite-direct-reference/SqliteDirectReference.csproj" -c Release \
  -p:ZeroTarget=osx-arm64 \
  -p:SqliteAssembly="$NUGET_PACKAGES/microsoft.data.sqlite.core/10.0.11/lib/net8.0/Microsoft.Data.Sqlite.dll"
```

Na execução relatada, o primeiro falhou com `NU1202`; o segundo falhou em `DbConnection`/`System.Data.Common` com `CS0012`. Essas falhas são esperadas para o experimento e não devem interromper as demais etapas.

## Domínio com adaptador LINQ mínimo

```bash
dotnet build "$RUN_DIR/bench/investigation/domain-shim/zero/DomainZero.csproj" -c Release \
  -p:ZeroTarget=osx-arm64 -p:PixDomainSource="$RUN_DIR/lab/src/Pix.Domain/Payments.cs"
dotnet build "$RUN_DIR/bench/investigation/domain-shim/dotnet/DomainDotnet.csproj" -c Release \
  -p:PixDomainProject="$RUN_DIR/lab/src/Pix.Domain/Pix.Domain.csproj"

python3 "$RUN_DIR/bench/investigation/domain-shim/compare.py" "$DOTNET_ROOT" \
  "$RUN_DIR/bench/investigation/domain-shim/dotnet/bin/Release/net10.0/DomainDotnet" \
  "$RUN_DIR/bench/investigation/domain-shim/zero/bin/Release/zero03/osx-arm64/DomainZero"
```

O comparador retorna código 1 quando os comportamentos diferem. Na execução relatada, o valor válido coincidiu, mas o Zero encerrou por `SIGABRT` no caso inválido; o comparador desabilita core dumps nos processos de teste. O adaptador implementa apenas o `Any` sobre `string` necessário àquele arquivo.

## Biblioteca Zero chamada pelo .NET

```bash
dotnet build "$RUN_DIR/bench/investigation/native/PixRuleNative.csproj" -c Release \
  -p:ZeroTarget=osx-arm64
dotnet build "$RUN_DIR/bench/investigation/host/Host.csproj" -c Release \
  -p:PixDomainProject="$RUN_DIR/lab/src/Pix.Domain/Pix.Domain.csproj"

NATIVE_LIB="$RUN_DIR/bench/investigation/native/bin/Release/zero03/osx-arm64/native/PixRuleNative.dylib"
HOST_DIR="$RUN_DIR/bench/investigation/host/bin/Release/net10.0"
cp "$NATIVE_LIB" "$HOST_DIR/PixRuleNative.dylib"
"$HOST_DIR/Host"
```

O host chama a regra real `PixRules.RequirePositive` e a versão Zero para os seis casos estabelecidos no protocolo. Ele encerra com código diferente de zero se houver discrepância.

## SQLite C chamado pelo Zero

```bash
SQLITE_STUB="$(xcrun --sdk macosx --show-sdk-path)/usr/lib/libsqlite3.tbd"
dotnet build "$RUN_DIR/bench/investigation/sqlite-native/SqliteNative.csproj" -c Release \
  -p:ZeroTarget=osx-arm64 -p:SqliteStub="$SQLITE_STUB"
"$RUN_DIR/bench/investigation/sqlite-native/bin/Release/zero03/osx-arm64/SqliteNative"
```

Saída esperada: `rows=1 total=8000`. O executável depende da biblioteca SQLite do sistema. O SQL usa dados fixos para demonstrar a chamada C e não implementa os contratos do participante real.

## Participante Native AOT experimental

```bash
rsync -a --exclude bin --exclude obj \
  "$RUN_DIR/lab/src/Pix.Participant/" "$RUN_DIR/participant-aot-probe/"
python3 "$RUN_DIR/bench/investigation/prepare_aot_probe.py" "$RUN_DIR/participant-aot-probe"
dotnet publish "$RUN_DIR/participant-aot-probe/Pix.Participant.csproj" \
  -c Release -r osx-arm64 -p:PublishAot=true -p:DebugType=none \
  -o "$RUN_DIR/participant-aot-probe-out"

# participant-fdd é produzido pelas instruções em ../REPRODUCE.md.
python3 "$RUN_DIR/bench/investigation/check_participant_routes.py" "$DOTNET_ROOT" \
  "$RUN_DIR/participant-fdd/Pix.Participant" \
  "$RUN_DIR/participant-aot-probe-out/Pix.Participant"
```

O preparador recusa sobrescrever um arquivo `AotJson.cs` existente e altera apenas a cópia descartável. O comparador exige os códigos HTTP esperados e verifica se os corpos JSON dos 14 casos são iguais. O patch gerado no teste está em [participant-aot-probe.patch](evidence/participant-aot-probe.patch).

## PSP original em Native AOT

```bash
dotnet publish "$RUN_DIR/lab/src/Pix.Psp/Pix.Psp.csproj" -c Release -r osx-arm64 \
  -p:PublishAot=true -p:DebugType=none -o "$RUN_DIR/psp-aot"
```

Esse comando só verifica a publicação. A execução e os testes distribuídos precisam da infraestrutura do próprio laboratório, com configuração e bancos isolados.
