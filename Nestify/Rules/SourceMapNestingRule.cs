using Nestify.Abstractions;
using System;
using System.Collections.Generic;

namespace Nestify.Rules;

internal class SourceMapNestingRule : INestingRule
{
    public bool CanHandle(string fileName)
    {
        return fileName.EndsWith(".map", StringComparison.OrdinalIgnoreCase);
    }

    public string FindParent(string fileName, HashSet<string> availableFiles)
    {
        // foo.dist.min.js.map → foo.dist.min.js
        var parent = fileName.Substring(0, fileName.Length - ".map".Length);

        return availableFiles.Contains(parent) ? parent : null;
    }
}
