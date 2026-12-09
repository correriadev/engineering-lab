using System.Security.Cryptography;
using System.Text;

namespace Pix.Lessons.Operations.Topology;
public static class Rollout
{
    public static bool ForPayment(string id, int percent) =>
        SHA256.HashData(Encoding.UTF8.GetBytes(id))[0] * 100 / 256 < percent;
}
