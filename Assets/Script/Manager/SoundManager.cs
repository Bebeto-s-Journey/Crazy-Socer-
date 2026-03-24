using UnityEngine;
using System;

namespace Manager_
{
    public class SoundManager : MonoBehaviour
    {
        public delegate void OnPlayersCollide();

        public OnPlayersCollide OnPlayerCollide; // The players will fire this event 2 time it may cuz some wear sound stuff

        public static SoundManager SoundInstance { get; private set; }

        private void Awake()
        {
            if (SoundInstance != null && SoundInstance != this) throw new Exception("There is more thane one SoundInstance 'SoundManager' in the scene");
            SoundInstance = this;
        }
        private void Start()
        {
            OnPlayerCollide += Players_OnPlayerCollide;
        }

        private void Players_OnPlayerCollide()
        {
            Debug.Log("Play Sound");
        }
    }
}
