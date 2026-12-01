using UnityEngine;
using MinecraftUltimate.Core;

namespace MinecraftUltimate.World
{
    public enum WeatherType { Clear, Rain, Snow, DenseFog, Thunderstorm }

    public class WeatherSystem : MonoBehaviour
    {
        public Light SunLight;
        public Light MoonLight;
        public WeatherType CurrentWeather = WeatherType.Clear;
        public ParticleSystem RainParticles;
        public ParticleSystem SnowParticles;

        private void Update()
        {
            if (GameManager.Instance == null || SunLight == null) return;
            float angle = ((GameManager.Instance.GameTimeHours - 6f) / 24f) * 360f;
            SunLight.transform.rotation = Quaternion.Euler(angle, 35f, 0f);
            if (MoonLight != null) MoonLight.transform.rotation = Quaternion.Euler(angle + 180f, 35f, 0f);
        }

        public void SetWeather(WeatherType w)
        {
            CurrentWeather = w;
            if (RainParticles != null) { if (w == WeatherType.Rain || w == WeatherType.Thunderstorm) RainParticles.Play(); else RainParticles.Stop(); }
            if (SnowParticles != null) { if (w == WeatherType.Snow) SnowParticles.Play(); else SnowParticles.Stop(); }
        }
    }
}
