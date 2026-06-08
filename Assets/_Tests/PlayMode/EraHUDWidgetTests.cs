using System.Collections;
using Evolucion.Core;
using Evolucion.UI.HUD;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Evolucion.Tests.PlayMode
{
    public class EraHUDWidgetTests
    {
        private GameObject _root;
        private EraHUDWidget _widget;
        private Text _eraNameText;
        private Image _eraIcon;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Root");
            _root.AddComponent<Canvas>();

            var widgetGo = new GameObject("EraHUDWidget");
            widgetGo.transform.SetParent(_root.transform);
            _widget = widgetGo.AddComponent<EraHUDWidget>();

            // Create child Text for era name
            var nameGo = new GameObject("EraNameText");
            nameGo.transform.SetParent(widgetGo.transform);
            _eraNameText = nameGo.AddComponent<Text>();

            // Create child Image for era icon
            var iconGo = new GameObject("EraIcon");
            iconGo.transform.SetParent(widgetGo.transform);
            _eraIcon = iconGo.AddComponent<Image>();
        }

        [TearDown]
        public void TearDown()
        {
            // Prevent static events from leaking between tests
            EraEvents.Clear();

            if (_root != null)
                Object.DestroyImmediate(_root);
        }

        // ── Helper ───────────────────────────────────────────────────

        private EraDefinition CreateTestEra()
        {
            var era = ScriptableObject.CreateInstance<EraDefinition>();
            era.eraName = "Stone Age";
            era.uiColor = new Color(0.5f, 0.3f, 0.1f); // brownish
            return era;
        }

        [UnityTest]
        public IEnumerator Show_WithEraDefined_SetsNameFromEra()
        {
            var era = CreateTestEra();
            EraEvents.NotifyEraLoaded(era);
            yield return null;

            // Wire up text field after era is cached
            var textField = typeof(EraHUDWidget).GetField("_eraNameText",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            textField.SetValue(_widget, _eraNameText);

            _widget.Show();
            yield return null;

            Assert.That(_eraNameText.text, Is.EqualTo("Stone Age"));
        }

        [UnityTest]
        public IEnumerator Show_WithEraDefined_SetsIconFromEra()
        {
            var era = CreateTestEra();
            // Create a small test texture for the sprite
            var tex = new Texture2D(2, 2);
            var sprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), Vector2.zero);
            era.icon = sprite;

            EraEvents.NotifyEraLoaded(era);
            yield return null;

            var iconField = typeof(EraHUDWidget).GetField("_eraIcon",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            iconField.SetValue(_widget, _eraIcon);

            _widget.Show();
            yield return null;

            Assert.That(_eraIcon.sprite, Is.SameAs(sprite));
        }

        [UnityTest]
        public IEnumerator Show_AppliesColorFromEra()
        {
            var era = CreateTestEra();
            EraEvents.NotifyEraLoaded(era);
            yield return null;

            var textField = typeof(EraHUDWidget).GetField("_eraNameText",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            textField.SetValue(_widget, _eraNameText);

            _widget.Show();
            yield return null;

            Assert.That(_eraNameText.color, Is.EqualTo(era.uiColor));
        }

        [UnityTest]
        public IEnumerator EraEventFires_WidgetUpdates()
        {
            var textField = typeof(EraHUDWidget).GetField("_eraNameText",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            textField.SetValue(_widget, _eraNameText);

            _widget.Show();
            yield return null;

            // Fire event after Show
            var era = CreateTestEra();
            EraEvents.NotifyEraLoaded(era);
            yield return null;

            Assert.That(_eraNameText.text, Is.EqualTo("Stone Age"));
        }

        [UnityTest]
        public IEnumerator Hide_UnsubscribesFromEvents()
        {
            var textField = typeof(EraHUDWidget).GetField("_eraNameText",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            textField.SetValue(_widget, _eraNameText);

            _widget.Show();
            yield return null;

            _widget.Hide();
            yield return null;

            // After Hide, firing the event should NOT update the text
            var era = CreateTestEra();
            era.eraName = "Bronze Age";
            EraEvents.NotifyEraLoaded(era);
            yield return null;

            // Text should still be whatever it was after Show (empty since no era was loaded before)
            // Actually it was set to empty because _currentEra was null in Show
            Assert.That(_eraNameText.text, Is.Empty,
                "After Hide, era events should not update the widget");
        }

        [Test]
        public void Show_WithNullFields_DoesNotThrow()
        {
            var orphanGo = new GameObject("OrphanEraHUDWidget");
            var orphan = orphanGo.AddComponent<EraHUDWidget>();

            Assert.DoesNotThrow(() => orphan.Show());

            Object.DestroyImmediate(orphanGo);
        }

        [Test]
        public void Hide_WithoutShow_DoesNotThrow()
        {
            Assert.DoesNotThrow(() => _widget.Hide());
        }
    }
}
