using System;

namespace Evolucion.Core
{
    /// <summary>
    /// Static event bus for era lifecycle events.
    /// Enables decoupled communication between assemblies
    /// without direct references (avoids circular deps).
    /// </summary>
    public static class EraEvents
    {
        public static event Action<EraDefinition> OnEraLoaded;

        public static void NotifyEraLoaded(EraDefinition era) => OnEraLoaded?.Invoke(era);

        /// <summary>
        /// Clears all subscribers. Use in TearDown to prevent test leakage.
        /// </summary>
        public static void Clear() => OnEraLoaded = null;
    }
}
