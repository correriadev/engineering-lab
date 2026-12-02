# Pix local, CI e experimento de sidecar

A aplicação inicia com Docker Compose, usando SQL Server Developer em Linux x86-64, RabbitMQ, Redis, API do PSP, worker e participante com SQLite em um volume distinto. Reserve memória para SQL Server e os demais contêineres. Os comandos de validação no host usam Bash, .NET 10 SDK, PowerShell, Node 22 e Python 3.12.

## Executar a stack

Na raiz, escolha credenciais locais e guarde os valores no ambiente enquanto reutilizar os volumes. Para uma stack nova e descartável, use:

```bash
export PIX_SQL_PASSWORD="Aa2!$(openssl rand -hex 18)"
export PIX_BROKER_PASSWORD="$(openssl rand -hex 24)"
export PIX_AUTH_SECRET="$(openssl rand -hex 32)"
export PIX_SQL_CONNECTION="Server=localhost,1433;Database=Pix;User Id=sa;Password=$PIX_SQL_PASSWORD;Encrypt=True;TrustServerCertificate=True"
export PIX_PSP_URL=http://127.0.0.1:5100
export PIX_PARTICIPANT_URL=http://127.0.0.1:5101
export PIX_REDIS=127.0.0.1:6379
docker compose up -d --build
scripts/ci/wait-http.sh "$PIX_PSP_URL/health/ready" "$PIX_PARTICIPANT_URL/health"
```

Abra a solução no IDE. Os projetos em `tests/` são suítes descobertas pelo Test Explorer. Para preparar a suíte de navegador e reproduzir a execução automatizada em Linux:

```bash
dotnet build engineering-lab.sln -c Release
pwsh tests/Pix.Sample.Tests/bin/Release/net10.0/playwright.ps1 install --with-deps chromium
scripts/ci/test-dotnet.sh
```

Abra `contracts/bruno` no Bruno e selecione o ambiente Local. Gere um token sintético com `python scripts/ci/lab_token.py conta-b` e informe-o na variável `labPayerToken` do ambiente. O CI fixa `@usebruno/cli@2.12.0`. Para gerar o relatório de cada requisição, partindo da raiz e com `bru` no PATH:

```bash
root="$PWD"
token="$(python scripts/ci/lab_token.py conta-b)"
(cd contracts/bruno && bru run --env Local --env-var "labPayerToken=$token" --reporter-junit "$root/artifacts/raw/bruno.xml")
python -m pip install 'pytest==8.4.2'
python -m pytest -q scripts/ci/test_redelivery.py --junitxml=artifacts/raw/redelivery.xml -o junit_logging=all
```

O último caso usa a mesma stack que executou a jornada de reentrega. Ele exige as duas observações do mesmo eventId, NACK após o commit e ACK de uma entrega que o RabbitMQ marcou como reentrega. O caso lê o razão SQL, o saldo via PSP e o extrato independente do participante depois desse ACK.

Para devoluções, o PSP verifica o token assinado e usa seu `sub` como identidade do recebedor; o cabeçalho `X-Receiver-Account` não identifica o solicitante. A chave e o emissor deste exercício são sintéticos e compartilhados localmente: integre um provedor de identidade real antes de usar a ideia fora do laboratório. Sem uma chave válida de pelo menos 32 bytes, o endpoint recusa tokens.

## Ler o Allure

```bash
mkdir -p artifacts/history
npm ci --prefix scripts/ci/reporting
python scripts/ci/sanitize_evidence.py artifacts/raw artifacts/results
python scripts/ci/allure_results.py artifacts/results artifacts/allure-results --browser-artifacts artifacts/browser-evidence --catalogue . --coverage artifacts/catalogue-coverage.json
node scripts/ci/reporting/node_modules/allure/cli.js generate artifacts/allure-results --config scripts/ci/allure.config.mjs --output artifacts/allure-report --clean
python -m http.server 8765 --bind 127.0.0.1 --directory artifacts/allure-report
```

Abra http://localhost:8765. O conversor lê TRX e JUnit reais, conserva resultados e detalhes de falha e anexa a saída do teste após remover credenciais. Para cada lição, associa classe e método ao verbete e apresenta módulo, hipótese e contraexemplo. Ao abrir o teste de navegador no Allure, o anexo “Tela do pagador” mostra o comprovante ou a tela no momento da falha. Recuperação, reentrega, sidecar, atualização e indisponibilidade operacional anexam observações em JSON quando o experimento produz evidência. Na execução bem-sucedida, o CI compara os hashes desses anexos com os arquivos que chegaram a `allure-report/data/attachments/`. O CI confronta as 192 entradas dos manifestos com os métodos efetivamente observados e preserva o relatório de lacunas. No GitHub Actions o job **Pix · build, tests and contracts** verifica cada suíte e preserva o relatório associado ao SHA. O histórico de até 30 execuções de main é transferido por artefatos de workflows anteriores. Configure esse nome de check como obrigatório ao proteger main.

## Reiniciar o coletor durante um pagamento

Com a stack Compose ativa e as variáveis acima configuradas, instale kind v0.29.0, kubectl e pytest. Execute `scripts/ci/kind-sidecar.sh`. O script usa somente o contexto de um novo cluster descartável, conecta o nó à rede Compose e carrega a imagem de PSP que o Compose construiu. Ele cria duas réplicas de API; cada Pod recebe um sidecar de telemetria que amostra o status e a latência HTTP de `/health`.

O teste reinicia apenas o coletor de um dos Pods, pausa a amostragem, liquida um Pix pela API do mesmo Pod e conta a movimentação no extrato independente. Em seguida, retoma as amostras e anexa a duração da lacuna, o identificador do pagamento e os contadores de reinício a `artifacts/raw/sidecar.xml`. O cluster é removido ao terminar. Em PR, o job escolhe esse ensaio quando muda a topologia correspondente. Cada push em main, agendamento e execução manual também exercita o perfil kind.

Use `docker compose stop` para interromper o laboratório preservando os dados; a criação posterior com as mesmas credenciais reutiliza os volumes.

## Fencing no armazenamento

O caso `SqlFencingTests` da suíte `Pix.Integration.Tests` usa um banco descartável por fixture, duas sessões SQL independentes e um relógio lógico persistido. A adquire o primeiro token e pausa. No limite de expiração, B assume e grava o checkpoint 201. Ao retomar, A tenta gravar 102. O SQL verifica o token sob trava na mesma operação de escrita e preserva 201. Uma escrita de controle sem guarda aceita o valor obsoleto. Por fim A volta a ser o dono, mas sua primeira época continua inválida. O relatório registra as épocas e os valores de controle. As tabelas desta lição ficam exclusivamente na base descartável da fixture.

### Regra de integração de main

A definição versionada em [.github/rulesets/main.json](../.github/rulesets/main.json) exige os checks **Pix · build, tests and contracts** e **Pix · release contract** em PRs contra `main`. A política foi desenhada para estudo individual, com zero aprovações humanas obrigatórias. O GitHub aplica regras administrativas cadastradas nas configurações do repositório. Um administrador pode importar o JSON em **Settings → Rules → Rulesets → New ruleset → Import a ruleset** e conferir o mesmo nome de check na regra ativa.
