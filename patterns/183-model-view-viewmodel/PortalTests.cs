using System.Text.Json;
using InstantPayments.Lessons.Operations.Portal;

namespace InstantPayments.Lessons.Operations.Tests;

public class PortalTests
{

    [Fact, Trait("Pattern", "Model-View-ViewModel")]
    public void Binding_updates_disabled_state_while_server_revalidates_amount()
    {
        var vm = new DraftViewModel(); var notifications = new List<string?>();
        vm.PropertyChanged += (_,args) => notifications.Add(args.PropertyName);
        vm.Apply("settled"); Assert.False(vm.CanSubmit); Assert.Equal("CanSubmit",notifications.Single());
        var forged = JsonSerializer.Serialize(new Draft("p",8000));
        Assert.Throws<InvalidOperationException>(() => BrowserDrafts.Restore(forged,2000));
        var accepted = new List<string>();
        void BrowserOnly(string draft,bool enabled) { if (enabled) accepted.Add(draft); }
        BrowserOnly(forged,true);
        Assert.Equal(forged,Assert.Single(accepted));
    }
}
