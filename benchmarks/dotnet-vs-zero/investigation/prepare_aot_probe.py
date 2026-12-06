#!/usr/bin/env python3
"""Apply a bounded AOT JSON experiment to a disposable Pix.Participant copy."""

import sys
from pathlib import Path


def replace_once(path, old, new):
    source = path.read_text()
    if source.count(old) != 1:
        raise RuntimeError(f"Expected one occurrence in {path}: {old}")
    path.write_text(source.replace(old, new))


def main(directory):
    root = Path(directory)
    context = root / "AotJson.cs"
    if context.exists():
        raise RuntimeError(f"Refusing to overwrite {context}")
    edits = {
        "Program.cs": [
            ("var builder = WebApplication.CreateBuilder(args);",
             "var builder = WebApplication.CreateBuilder(args);\n"
             "builder.Services.ConfigureHttpJsonOptions(options =>\n"
             "    options.SerializerOptions.TypeInfoResolverChain.Insert(0, ParticipantJsonContext.Default));"),
            ('new { status = "ok" }', 'new StatusResponse("ok")'),
            ('new { error = "invalid_rule" }', 'new ErrorResponse("invalid_rule")'),
            ('new { erro = "regra_invalida" }', 'new ErroResponse("regra_invalida")'),
            ('store.Statement().Select(LegacySettlement.From)', 'store.Statement().Select(LegacySettlement.From).ToArray()'),
        ],
        "SettlementRoutes.cs": [
            ('new { error = "invalid_instruction" }', 'new ErrorResponse("invalid_instruction")'),
            ('new { error = "identity_reused" }', 'new ErrorResponse("identity_reused")'),
            ('new { erro = "instrucao_invalida" }', 'new ErroResponse("instrucao_invalida")'),
            ('new { erro = "identidade_reutilizada" }', 'new ErroResponse("identidade_reutilizada")'),
        ],
        "DirectoryRoutes.cs": [
            ('new { key, receiver = "account-b" }', 'new DirectoryResponse(key, "account-b")'),
            ('new { key, receiver = "conta-b" }', 'new DirectoryResponse(key, "conta-b")'),
            ('new { chave, recebedor = "conta-b" }', 'new DiretorioResponse(chave, "conta-b")'),
            ('new { queries = journal.Get<int>(id) }', 'new QueriesResponse(journal.Get<int>(id))'),
        ],
    }
    for filename, replacements in edits.items():
        for old, new in replacements:
            replace_once(root / filename, old, new)
    context.write_text('''using System.Text.Json.Serialization;
using Pix.Participant;

internal sealed record StatusResponse(string Status);
internal sealed record ErrorResponse(string Error);
internal sealed record ErroResponse(string Erro);
internal sealed record DirectoryResponse(string Key, string Receiver);
internal sealed record DiretorioResponse(string Chave, string Recebedor);
internal sealed record QueriesResponse(int Queries);

[JsonSerializable(typeof(ReceiverRule))]
[JsonSerializable(typeof(LegacyReceiverRule))]
[JsonSerializable(typeof(Instruction))]
[JsonSerializable(typeof(LegacyInstruction))]
[JsonSerializable(typeof(Settlement))]
[JsonSerializable(typeof(LegacySettlement))]
[JsonSerializable(typeof(List<Settlement>))]
[JsonSerializable(typeof(IReadOnlyList<Settlement>))]
[JsonSerializable(typeof(LegacySettlement[]))]
[JsonSerializable(typeof(TraceObservation[]))]
[JsonSerializable(typeof(StatusResponse))]
[JsonSerializable(typeof(ErrorResponse))]
[JsonSerializable(typeof(ErroResponse))]
[JsonSerializable(typeof(DirectoryResponse))]
[JsonSerializable(typeof(DiretorioResponse))]
[JsonSerializable(typeof(QueriesResponse))]
internal partial class ParticipantJsonContext : JsonSerializerContext { }
''')


if __name__ == "__main__":
    if len(sys.argv) != 2:
        raise SystemExit("usage: prepare_aot_probe.py DISPOSABLE_PARTICIPANT_DIRECTORY")
    main(sys.argv[1])
