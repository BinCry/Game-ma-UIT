using UnityEngine;
using UnityEngine.Audio;
using Project404.Core;

namespace Project404.Systems
{
    public sealed class AudioStateController : MonoBehaviour
    {
        [SerializeField] private AudioMixer audioMixer;
        [SerializeField] private MentalStateSystem mentalStateSystem;
        [SerializeField] private GlitchDirector glitchDirector;
        [SerializeField] private string masterVolumeParameter = "MasterVolume";
        [SerializeField] private string musicVolumeParameter = "MusicVolume";
        [SerializeField] private string sfxVolumeParameter = "SfxVolume";
        [SerializeField] private string glitchVolumeParameter = "GlitchVolume";

        private float cachedMentalState = 1f;
        private float cachedGlitchIntensity;

        private void Awake()
        {
            if (mentalStateSystem == null)
            {
                mentalStateSystem = FindFirstObjectByType<MentalStateSystem>();
            }

            if (glitchDirector == null)
            {
                glitchDirector = FindFirstObjectByType<GlitchDirector>();
            }
        }

        private void OnEnable()
        {
            if (mentalStateSystem != null)
            {
                mentalStateSystem.MentalStateChanged += HandleMentalStateChanged;
                HandleMentalStateChanged(mentalStateSystem.CurrentNormalized);
            }

            if (glitchDirector != null)
            {
                glitchDirector.GlitchIntensityChanged += HandleGlitchChanged;
                HandleGlitchChanged(glitchDirector.CurrentGlitchIntensity);
            }
        }

        private void OnDisable()
        {
            if (mentalStateSystem != null)
            {
                mentalStateSystem.MentalStateChanged -= HandleMentalStateChanged;
            }

            if (glitchDirector != null)
            {
                glitchDirector.GlitchIntensityChanged -= HandleGlitchChanged;
            }
        }

        public void ApplySettings(SettingsSaveData settings)
        {
            if (settings == null)
            {
                return;
            }

            SetMixerVolume(masterVolumeParameter, settings.MasterVolume);
            SetMixerVolume(musicVolumeParameter, settings.MusicVolume);
            SetMixerVolume(sfxVolumeParameter, settings.SfxVolume);
        }

        public void ApplyMood(float mentalStateNormalized, float glitchIntensity)
        {
            cachedMentalState = Mathf.Clamp01(mentalStateNormalized);
            cachedGlitchIntensity = Mathf.Clamp01(glitchIntensity);
            UpdateMixer();
        }

        private void HandleMentalStateChanged(float value)
        {
            cachedMentalState = Mathf.Clamp01(value);
            UpdateMixer();
        }

        private void HandleGlitchChanged(float value)
        {
            cachedGlitchIntensity = Mathf.Clamp01(value);
            UpdateMixer();
        }

        private void UpdateMixer()
        {
            if (audioMixer == null)
            {
                return;
            }

            SetLinearVolume(masterVolumeParameter, Mathf.Lerp(0.9f, 0.25f, 1f - cachedMentalState));
            SetLinearVolume(musicVolumeParameter, Mathf.Lerp(0.95f, 0.2f, cachedGlitchIntensity));
            SetLinearVolume(sfxVolumeParameter, Mathf.Lerp(1f, 0.5f, cachedGlitchIntensity * 0.5f));
            SetLinearVolume(glitchVolumeParameter, Mathf.Lerp(0.05f, 1f, cachedGlitchIntensity));
        }

        private void SetMixerVolume(string parameterName, float linearVolume)
        {
            if (audioMixer == null || string.IsNullOrWhiteSpace(parameterName))
            {
                return;
            }

            audioMixer.SetFloat(parameterName, LinearToDecibels(Mathf.Clamp01(linearVolume)));
        }

        private void SetLinearVolume(string parameterName, float linearVolume)
        {
            SetMixerVolume(parameterName, linearVolume);
        }

        private static float LinearToDecibels(float linearVolume)
        {
            var clamped = Mathf.Clamp(linearVolume, 0.0001f, 1f);
            return Mathf.Log10(clamped) * 20f;
        }
    }
}
