using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nestify.Commands;
using Nestify.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Nestify.Tests.Commands
{
    [TestClass]
    public class NestFilesCommandTests
    {
        [TestMethod]
        public void CommandSet_IsValidGuid()
        {
            Guid commandSet = NestFilesCommand.CommandSet;

            Assert.AreNotEqual(Guid.Empty, commandSet);
        }

        [TestMethod]
        public void CommandId_IsNonZero()
        {
            Assert.AreNotEqual(0, NestFilesCommand.CommandId);
        }

        [TestMethod]
        public void Instance_IsNullBeforeInitialization()
        {
            Assert.IsNull(NestFilesCommand.Instance);
        }

        [TestMethod]
        [DataRow("b.cs", "", "a.cs,c.cs,d.cs", DisplayName = "Single file: siblings without itself")]
        [DataRow("b.cs,c.cs", "", "a.cs,b.cs,c.cs,d.cs", DisplayName = "Multi-select: siblings and the selection")]
        [DataRow("b.cs,c.cs", "d.cs", "a.cs,b.cs,c.cs", DisplayName = "Children of the selection are excluded")]
        [DataRow("b.cs,package.json", "", "a.cs,b.cs,c.cs,d.cs,package.json", DisplayName = "Selected config file")]
        public void GetParentCandidates_OffersSiblings(string selected, string descendants, string expected)
        {
            var directory = Path.Combine(Path.GetTempPath(), "NestifyTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            try
            {
                foreach (var name in new[] { "a.cs", "b.cs", "c.cs", "d.cs", "package.json" })
                    File.WriteAllText(Path.Combine(directory, name), "");

                var result = NestFilesCommand.GetParentCandidates(
                    new SiblingFileProvider(new FileValidator()), directory,
                    selected.Split(',').ToList(),
                    new HashSet<string>(descendants.Split(','), StringComparer.OrdinalIgnoreCase));

                Assert.AreEqual(expected, string.Join(",", result));
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        [TestMethod]
        public void CommandId_IsDistinctFromUnnestFilesCommand()
        {
            Assert.AreNotEqual(UnnestFilesCommand.CommandId, NestFilesCommand.CommandId);
        }

        [TestMethod]
        public void CommandId_IsDistinctFromAutoNestCommand()
        {
            Assert.AreNotEqual(AutoNestCommand.CommandId, NestFilesCommand.CommandId);
        }
    }
}
