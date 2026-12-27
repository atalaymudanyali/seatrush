using System.Xml.Linq;

namespace Seatrush.UnitTests;

/// <summary>
/// The compiler stops a layer from using what it doesn't reference. These tests stop
/// someone from quietly adding the reference.
/// </summary>
public class LayerTests
{
    [Fact]
    public void Domain_references_nothing() =>
        Assert.Empty(ReferencesOf("Seatrush.Domain"));

    [Fact]
    public void Application_references_only_the_domain() =>
        Assert.Equal(["Seatrush.Domain"], ReferencesOf("Seatrush.Application"));

    /// <summary>Every project, package and framework that a project file asks for.</summary>
    private static string[] ReferencesOf(string project)
    {
        var file = Path.Combine(RepositoryRoot(), "src", project, $"{project}.csproj");

        return XDocument.Load(file)
            .Descendants()
            .Where(element => element.Name.LocalName is "ProjectReference" or "PackageReference" or "FrameworkReference")
            .Select(element => element.Attribute("Include")!.Value)
            // "..\Seatrush.Domain\Seatrush.Domain.csproj" becomes "Seatrush.Domain".
            .Select(name => name.EndsWith(".csproj") ? name.Split('\\', '/')[^1][..^".csproj".Length] : name)
            .ToArray();
    }

    /// <summary>Tests run from bin/, so walk up until the solution file is there.</summary>
    private static string RepositoryRoot()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "Seatrush.slnx")))
            folder = folder.Parent;

        return folder?.FullName ?? throw new InvalidOperationException("Seatrush.slnx not found.");
    }
}
