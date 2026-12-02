using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.Extensions.DependencyInjection;
using Pix.Domain;
using Pix.Fundamentals;
using Xunit;

namespace Pix.Fundamentals.Tests;

public class FundamentalsTests
{
    [Fact]
    public void Ocp_Dip_and_encapsulation_preserve_balance_when_a_policy_is_added()
    {
        var funds = new AvailableFunds(10000);
        var another = new AvailableFunds(10000);
        var container = new ServiceCollection();
        container.AddSingleton<IAmountPolicy, PositiveAmount>();
        container.AddSingleton<IAmountPolicy>(new UpTo(8000));
        container.AddTransient<ReservationService>();
        using var services = container.BuildServiceProvider();
        var service = services.GetRequiredService<ReservationService>();
        Assert.False(service.TryReserve(funds, 8001));
        Assert.True(service.TryReserve(funds, 8000));
        Assert.False(service.TryReserve(funds, -1));
        Assert.Equal(2000, funds.Cents);
        Assert.Equal(10000, another.Cents);
        // A last-registration-only consumer silently drops a mandatory policy.
        Assert.True(services.GetRequiredService<IAmountPolicy>().Accepts(-1));
    }

    public sealed class Probe<T> { }
    public sealed class Request { }
    public sealed class Clock { }
    public sealed class Transient { }
    public sealed class Captive(Request request) { public Request Request { get; } = request; }

    [Fact]
    public void Di_distinguishes_lifetimes_open_generics_and_captive_dependencies()
    {
        var registrations = new ServiceCollection()
            .AddScoped<Request>().AddSingleton<Clock>().AddTransient<Transient>()
            .AddScoped(typeof(Probe<>), typeof(Probe<>));
        using var services = registrations.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        using var first = services.CreateScope();
        using var second = services.CreateScope();
        var a = first.ServiceProvider;
        var b = second.ServiceProvider;
        Assert.Same(a.GetRequiredService<Request>(), a.GetRequiredService<Request>());
        Assert.NotSame(a.GetRequiredService<Request>(), b.GetRequiredService<Request>());
        Assert.Same(a.GetRequiredService<Clock>(), b.GetRequiredService<Clock>());
        Assert.NotSame(a.GetRequiredService<Transient>(), a.GetRequiredService<Transient>());
        Assert.Same(a.GetRequiredService<Probe<Payment>>(), a.GetRequiredService<Probe<Payment>>());
        Assert.NotSame(a.GetRequiredService<Probe<Payment>>(), a.GetRequiredService<Probe<PaymentRequest>>());
        registrations.AddSingleton<Captive>();
        using var broken = registrations.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        Assert.Throws<InvalidOperationException>(() => broken.GetRequiredService<Captive>());
    }

    [Theory]
    [InlineData("public sealed class Canal : ReceiptExporter { protected override string Format(long x) => Scale.ToString(); }", "")]
    [InlineData("public sealed class Canal : ReceiptExporter { protected override string Format(long x) => Currency; }", "CS0122,CS0103")]
    [InlineData("public sealed class Canal : ReceiptExporter { protected override string Format(long x) => CentsPerReal.ToString(); }", "CS0122,CS0103")]
    [InlineData("public class Alterado : TextReceipt { }", "CS0509")]
    [InlineData("class Cliente { void Set(AvailableFunds f) { f.Cents = 123; } }", "CS0200,CS0272")]
    public void Compiling_an_external_consumer_demonstrates_access_modifiers(string source, string expectedDiagnostics)
    {
        var trusted = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator);
        var references = trusted.Append(typeof(ReceiptExporter).Assembly.Location).Distinct()
            .Select(path => MetadataReference.CreateFromFile(path)).ToArray();
        var compilation = CSharpCompilation.Create("Pix.ConsumerLesson",
            [CSharpSyntaxTree.ParseText("using Pix.Fundamentals; " + source)], references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        var errors = compilation.GetDiagnostics().Where(error => error.Severity == DiagnosticSeverity.Error).ToArray();
        if (expectedDiagnostics.Length == 0) Assert.Empty(errors);
        else Assert.Contains(errors, e => expectedDiagnostics.Split(',').Contains(e.Id));
    }

    [Fact]
    public void Financial_domain_is_independent_of_storage_web_framework_and_broker()
    {
        var dependencies = typeof(Payment).Assembly.GetReferencedAssemblies().Select(n => n.Name ?? "");
        Assert.DoesNotContain(dependencies, name => new[] { "Microsoft.AspNetCore", "Microsoft.Data.Sql", "RabbitMQ", "Redis", "Pix.Psp" }
            .Any(forbidden => name.Contains(forbidden, StringComparison.OrdinalIgnoreCase)));
    }
}
