using System.Reflection;

namespace InstantPayments.Lessons.Operations.Portal;

[AttributeUsage(AttributeTargets.Method)] public sealed class OperatorActionAttribute : Attribute { }
public static class OperatorActions
{
    public static string[] For(object model) => model.GetType().GetMethods()
        .Where(m => m.IsDefined(typeof(OperatorActionAttribute))).Select(m => m.Name).ToArray();
}
