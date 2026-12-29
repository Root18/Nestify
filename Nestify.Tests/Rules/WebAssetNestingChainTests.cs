using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nestify.Services;
using System;
using System.Collections.Generic;

namespace Nestify.Tests.Rules
{
    [TestClass]
    public class WebAssetNestingChainTests
    {
        private readonly AutoNestRuleEngine _engine = new AutoNestRuleEngine(NestifyPackage.CreateRules());

        [TestMethod]
        [DataRow("module.js", null)]
        [DataRow("module.dist.js", "module.js")]
        [DataRow("module.dist.min.js", "module.dist.js")]
        [DataRow("module.dist.min.js.map", "module.dist.min.js")]
        [DataRow("site.css.map", "site.css")]
        [DataRow("orphan.dist.js", null)]
        [DataRow("orphan.js.map", null)]
        public void FindParent_BuildsMultiLevelChain(string fileName, string expected)
        {
            var files = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "module.js", "module.dist.js", "module.dist.min.js", "module.dist.min.js.map",
                "site.css", "site.css.map", "orphan.dist.js", "orphan.js.map"
            };

            Assert.AreEqual(expected, _engine.FindParent(fileName, files));
        }

        [TestMethod]
        public void FindParent_DistJsMissing_FallsBackToSource()
        {
            var files = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "module.js", "module.dist.min.js" };

            Assert.AreEqual("module.js", _engine.FindParent("module.dist.min.js", files));
        }
    }
}
