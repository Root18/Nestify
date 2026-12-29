using Nestify.Abstractions;
using System;
using System.Collections.Generic;

namespace Nestify.Rules;

/// <summary>
/// Also covers foo.dist.min.js when foo.dist.js does not exist; when it does,
/// <see cref="JavaScriptMinNestingRule"/> wins because it is registered first.
/// </summary>
internal class JavaScriptDistNestingRule : INestingRule
{
    private static readonly string[] Suffixes = [".dist.js", ".dist.min.js"];

    public bool CanHandle(string fileName)
    {
        return Array.Exists(Suffixes, s => fileName.EndsWith(s, StringComparison.OrdinalIgnoreCase));
    }

    public string FindParent(string fileName, HashSet<string> availableFiles)
    {
        // foo.dist.js, foo.dist.min.js → foo.js
        var suffix = Array.Find(Suffixes, s => fileName.EndsWith(s, StringComparison.OrdinalIgnoreCase));
        var parent = fileName.Substring(0, fileName.Length - suffix.Length) + ".js";

        return availableFiles.Contains(parent) ? parent : null;
    }
}
