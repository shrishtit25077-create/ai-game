using System;
using System.Collections.Generic;
using UnityEngine;

namespace ParadoxMarket.Core
{
    [Serializable]
    public class NamedAudioClip
    {
        public string key;
        public AudioClip clip;
    }

    /// <summary>
    /// Maps string audio keys to AudioClip assets stored in Assets/Audio.
    /// </summary>
    [CreateAssetMenu(fileName = "AudioRegistry", menuName = "Paradox Market/Audio Registry")]
    public class AudioRegistry : ScriptableObject
    {
        public List<NamedAudioClip> clips = new List<NamedAudioClip>();
    }
}
