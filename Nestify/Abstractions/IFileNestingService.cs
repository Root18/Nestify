using EnvDTE;
using Microsoft.VisualStudio.Shell.Interop;

namespace Nestify.Abstractions;

internal interface IFileNestingService
{
    /// <returns>False when the project system rejected the change.</returns>
    bool NestFile(ProjectItem childItem, ProjectItem parentItem, IVsHierarchy hierarchy,
        IVsBuildPropertyStorage storage);

    /// <returns>False when the project system rejected the change.</returns>
    bool UnnestFile(ProjectItem childItem, IVsHierarchy hierarchy, IVsBuildPropertyStorage storage);
}