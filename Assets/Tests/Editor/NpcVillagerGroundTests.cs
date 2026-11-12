using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace CozyFishing.Tests
{
    // Walkers raycast down to stay on the terrain. The probe must ignore the villager's own
    // capsule: it sits just under the cast origin, so a hit would snap the NPC to its own head.
    public sealed class NpcVillagerGroundTests
    {
        static Type VillagerType()
        {
            var type = AppDomain.CurrentDomain.GetAssemblies()
                .Select(a => a.GetType("CozyFishing.World.NpcVillager"))
                .FirstOrDefault(t => t != null);
            Assert.That(type, Is.Not.Null, "The game must implement NpcVillager.");
            return type;
        }

        [Test]
        public void GroundProbeIgnoresTheVillagersOwnCapsule()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            var villager = new GameObject("Test Villager", typeof(CapsuleCollider));
            try
            {
                ground.transform.position = Vector3.zero;
                var capsule = villager.GetComponent<CapsuleCollider>();
                capsule.center = new Vector3(0f, 0.8f, 0f);
                capsule.height = 1.6f;
                capsule.radius = 0.3f;
                var type = VillagerType();
                var component = villager.AddComponent(type);
                Physics.SyncTransforms();

                var groundY = type.GetMethod("GroundY", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.That(groundY, Is.Not.Null, "NpcVillager must expose its ground probe.");
                float y = (float)groundY.Invoke(component, new object[] { Vector3.zero });

                Assert.That(y, Is.EqualTo(0f).Within(0.01f), "The probe snapped to the villager's own collider instead of the ground.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(villager);
                UnityEngine.Object.DestroyImmediate(ground);
            }
        }
    }
}
