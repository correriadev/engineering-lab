using Pix.Domain;
using Xunit;

namespace Pix.Domain.Tests;

public sealed class PaymentRulesTests
{
    [Theory]
    [InlineData(1L)]
    [InlineData(8000L)]
    [InlineData(long.MaxValue)]
    public void Iniciar_preserva_cada_centavo(long value)
    {
        var request = new PaymentRequest("conta-a", "externa-b", value);
        request.Validate();
        Assert.Equal(value, request.ValorCentavos);
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(-1L)]
    [InlineData(long.MinValue)]
    public void Valor_de_pagamento_e_devolucao_precisa_ser_positivo(long invalid)
    {
        var request = new PaymentRequest("conta-a", "externa-b", invalid);
        Assert.Equal("valor_invalido", Assert.Throws<PixRuleException>(request.Validate).Code);
        Assert.Equal("valor_invalido", Assert.Throws<PixRuleException>(() => PixRules.RequirePositive(invalid)).Code);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("conta\nexterna")]
    [InlineData("conta-a ")]
    public void Identidade_ambigua_e_rejeitada_antes_de_criar_movimento(string invalid)
    {
        var request = new PaymentRequest("conta-a", invalid, 100);
        Assert.Equal("identificador_invalido", Assert.Throws<PixRuleException>(request.Validate).Code);
    }

    [Fact]
    public void Respeita_limite_exato_do_identificador_para_impedir_truncamento_em_SQL()
    {
        new PaymentRequest(new string('a', 100), "externa-b", 1).Validate();
        Assert.Throws<PixRuleException>(() => new PaymentRequest(new string('a', 101), "externa-b", 1).Validate());
        Assert.Throws<PixRuleException>(() => (new PaymentRequest("a","b",1) { PixKey = new string('k',129) }).Validate());
    }

    [Fact]
    public void Conta_de_origem_e_conta_de_destino_devem_ser_distintas_neste_sample()
    {
        var request = new PaymentRequest("conta-a", "conta-a", 8000);
        Assert.Equal("mesma_conta", Assert.Throws<PixRuleException>(request.Validate).Code);
    }

    [Theory]
    [InlineData(PixRules.Settled, true)]
    [InlineData(PixRules.Rejected, true)]
    [InlineData(PixRules.Unknown, false)]
    public void Resultado_inconclusivo_preserva_o_fluxo_de_conciliacao(string result, bool terminal)
    {
        PixRules.RequireResult(result);
        Assert.Equal(terminal, PixRules.IsTerminal(result));
    }

    [Theory]
    [InlineData(PixRules.Accepted)]
    [InlineData("pago")]
    [InlineData("")]
    public void Resultado_de_transporte_desconhecido_nao_autoriza_transicao(string result)
    {
        Assert.Equal("resultado_invalido", Assert.Throws<PixRuleException>(() => PixRules.RequireResult(result)).Code);
    }
}
