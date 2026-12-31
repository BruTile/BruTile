// Copyright (c) BruTile developers team. All rights reserved. See License.txt in the project root for license information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace BruTile.Tests.Documentation;

/// <summary>
/// The readme of a NuGet package can not include code from a sample when it is built, like the documentation
/// site does. These tests keep the code in the readme equal to the code of a sample that compiles.
/// </summary>
[TestFixture]
public class PackageReadmeTests
{
    private const string GettingStartedSample = "Samples/BruTile.GettingStarted/Program.cs";

    [TestCase("BruTile/README.md")]
    [TestCase("BruTile.MbTiles/README.md")]
    public void CodeInPackageReadmeIsInTheGettingStartedSample(string readme)
    {
        // Arrange
        var root = FindRepositoryRoot();
        var sampleLines = File.ReadAllLines(Path.Combine(root, GettingStartedSample))
            .Select(l => l.Trim()).ToHashSet();

        // Act
        var codeLines = GetCodeLines(File.ReadAllLines(Path.Combine(root, readme))).ToList();
        var missing = codeLines.Where(l => !sampleLines.Contains(l)).ToList();

        // Assert
        Assert.That(codeLines, Is.Not.Empty, $"'{readme}' has no C# code block.");
        Assert.That(missing, Is.Empty,
            $"'{readme}' has code that is not in '{GettingStartedSample}'. Change the sample first, check that it " +
            $"compiles, and copy the lines to the readme. Lines:{Environment.NewLine}" +
            string.Join(Environment.NewLine, missing));
    }

    /// <summary>
    /// Returns the statements in the C# code blocks. Comments and using directives are left out, because the
    /// readme explains the code in its own words and shows the namespaces that a reader needs.
    /// </summary>
    private static IEnumerable<string> GetCodeLines(IEnumerable<string> readmeLines)
    {
        var inCode = false;
        foreach (var line in readmeLines.Select(l => l.Trim()))
        {
            if (line.StartsWith("```"))
            {
                inCode = line == "```csharp";
                continue;
            }

            if (!inCode || line.Length == 0 || line.StartsWith("//")) continue;
            if (line.StartsWith("using ") && !line.StartsWith("using var ")) continue;
            yield return line;
        }
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "BruTile.sln")))
            directory = directory.Parent;
        return directory?.FullName ?? throw new InvalidOperationException("Could not find BruTile.sln.");
    }
}
