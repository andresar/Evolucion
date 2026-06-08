using UnityEngine;

namespace Evolucion.Core
{
    /// <summary>
    /// Genera sonidos simples (beeps) programáticamente sin archivos de audio.
    /// </summary>
    public static class AudioHelper
    {
        private static AudioSource _sharedSource;
        private static AudioClip _beepClip;

        /// <summary>
        /// Reproduce un beep corto. Crea un AudioSource compartido si no existe.
        /// </summary>
        public static void PlayBeep(float frequency = 440f, float duration = 0.08f, float volume = 0.5f)
        {
            if (_sharedSource == null)
            {
                var go = new GameObject("[AudioHelper]");
                Object.DontDestroyOnLoad(go);
                _sharedSource = go.AddComponent<AudioSource>();
                _sharedSource.playOnAwake = false;
                _sharedSource.volume = volume;
            }

            if (_beepClip == null || _beepClip.length != duration)
            {
                _beepClip = GenerateSineWave(frequency, duration, 48000);
            }

            _sharedSource.PlayOneShot(_beepClip, volume);
        }

        /// <summary>
        /// Reproduce un sonido de "avance de era" más largo y grave.
        /// </summary>
        public static void PlayAdvanceSound()
        {
            float duration = 0.5f;
            int sampleRate = 48000;
            int samples = Mathf.RoundToInt(sampleRate * duration);

            var clip = AudioClip.Create("AdvanceSound", samples, 1, sampleRate, false);
            var buffer = new float[samples];

            // Tono ascendente (de 220 a 880 Hz)
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                float freq = Mathf.Lerp(220f, 880f, t / duration);
                float envelope = Mathf.Clamp01(1f - (t / duration) * 0.3f); // fade out suave
                buffer[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * envelope * 0.4f;
            }

            clip.SetData(buffer, 0);

            if (_sharedSource == null)
            {
                var go = new GameObject("[AudioHelper]");
                Object.DontDestroyOnLoad(go);
                _sharedSource = go.AddComponent<AudioSource>();
                _sharedSource.playOnAwake = false;
                _sharedSource.volume = 0.5f;
            }

            _sharedSource.PlayOneShot(clip);
        }

        private static AudioClip GenerateSineWave(float frequency, float duration, int sampleRate = 48000)
        {
            int samples = Mathf.RoundToInt(sampleRate * duration);
            var clip = AudioClip.Create("Beep", samples, 1, sampleRate, false);
            var buffer = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                // Envelope: attack 0.005s, decay 0.01s
                float envelope = Mathf.Clamp01(t / 0.005f) * Mathf.Clamp01((duration - t) / 0.01f);
                buffer[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope * 0.5f;
            }

            clip.SetData(buffer, 0);
            return clip;
        }
    }
}
