using InstantPayments.Lessons.Operations.Topology;

namespace InstantPayments.Lessons.Operations.Tests;

public class TopologyTests
{

    [Fact, Trait("Pattern", "Leader Election")]
    public void Former_leader_cannot_overwrite_the_new_cursor()
    {
        var cluster = new Coordinator();
        long first = cluster.Acquire("old", 0, 5)!.Value;
        Assert.Null(cluster.Acquire("new", 4, 5));
        long second = cluster.Acquire("new", 5, 5)!.Value;
        Assert.True(cluster.Write(second, 6, 42)); Assert.False(cluster.Write(first, 6, 4)); Assert.Equal(42, cluster.Cursor);
        int unfenced = 42;
        void Save(int next) => unfenced = next;
        Save(4); Assert.Equal(4, unfenced);
    }
}
