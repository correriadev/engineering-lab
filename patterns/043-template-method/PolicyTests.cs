using InstantPayments.Lessons.Core.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public class PolicyTests
{

    [Fact]
    public void TemplateMethodValidatesEveryImportFormat()
    {
        Assert.Equal(new CsvImporter().Import(["P,B,8"]), new PipeImporter().Import(["P|B|8"]));
        Assert.Throws<FormatException>(() => new PipeImporter().Import(["P||0"]));
        static Request UncheckedImport(string line)
        {
            var fields = line.Split('|');
            return new(fields[0], fields[1], long.Parse(fields[2]));
        }
        Assert.Equal(0, UncheckedImport("P||0").Cents);
    }
}
