using UnityEngine;

namespace MinecraftUltimate.Audio
{
    public class SpatialAudioManager : MonoBehaviour
    {
        public void Play3DSound(AudioClip clip, Vector3 pos, float vol = 1f) { if (clip != null) AudioSource.PlayClipAtPoint(clip, pos, vol); }
    }
}
