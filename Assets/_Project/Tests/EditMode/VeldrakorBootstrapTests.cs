using NUnit.Framework;
using UnityEngine;
using Veldrakor.Runtime;

namespace Veldrakor.Tests.EditMode
{
    public sealed class VeldrakorBootstrapTests
    {
        [Test]
        public void BootstrapExposesProjectStage()
        {
            var gameObject = new GameObject("Bootstrap");
            var bootstrap = gameObject.AddComponent<VeldrakorBootstrap>();

            Assert.That(bootstrap.ProjectStage, Is.EqualTo("Unity port bootstrap"));

            Object.DestroyImmediate(gameObject);
        }
    }
}

