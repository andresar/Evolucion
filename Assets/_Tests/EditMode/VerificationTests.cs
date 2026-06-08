using System;
using System.Linq;
using System.Reflection;
using Evolucion.Core;
using Evolucion.Managers;
using NUnit.Framework;
using UnityEngine;

namespace Evolucion.Tests.EditMode
{
    public class VerificationTests
    {
        [Test]
        public void CoreNamespace_Exists()
        {
            var type = typeof(EraDefinition);
            Assert.That(type.Namespace, Is.EqualTo("Evolucion.Core"));
        }

        [Test]
        public void ManagersNamespace_Exists()
        {
            var type = typeof(EraManager);
            Assert.That(type.Namespace, Is.EqualTo("Evolucion.Managers"));
        }

        [Test]
        public void ScriptableObject_EraDefinition_CanBeCreated()
        {
            var era = ScriptableObject.CreateInstance<EraDefinition>();
            Assert.That(era, Is.Not.Null);
            Assert.That(era, Is.InstanceOf<EraDefinition>());
        }

        [Test]
        public void CoreAssembly_HasRequiredTypes()
        {
            var asm = Assembly.GetAssembly(typeof(EraDefinition));
            var types = asm.GetExportedTypes();

            Assert.That(types.Any(t => t == typeof(EraDefinition)), Is.True);
            Assert.That(types.Any(t => t == typeof(BaseSystem)), Is.True);
            Assert.That(types.Any(t => t == typeof(BaseUIWidget)), Is.True);
        }

        [Test]
        public void GameAssembly_HasRequiredTypes()
        {
            var asm = Assembly.GetAssembly(typeof(GameManager));
            var types = asm.GetExportedTypes();

            Assert.That(types.Any(t => t == typeof(GameManager)), Is.True);
            Assert.That(types.Any(t => t.Name == "SaveSystem"), Is.True);
            Assert.That(types.Any(t => t.Name == "GameSaveData"), Is.True);
        }

        [Test]
        public void AllSystemInterfaces_Exist()
        {
            var asm = Assembly.GetAssembly(typeof(EraDefinition));
            var interfaces = new[]
            {
                typeof(IEconomySystem),
                typeof(ISurvivalSystem),
                typeof(ICraftingSystem),
                typeof(ITechnologySystem),
                typeof(IAutomationSystem),
                typeof(IEducationSystem)
            };

            foreach (var iface in interfaces)
            {
                Assert.That(asm.GetExportedTypes().Contains(iface),
                    $"Interface {iface.Name} not found in Evolucion.Core");
            }
        }
    }
}
