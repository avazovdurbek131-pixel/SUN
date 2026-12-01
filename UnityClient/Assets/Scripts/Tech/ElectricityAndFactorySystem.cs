using UnityEngine;

namespace MinecraftUltimate.Tech
{
    public class PowerNode : MonoBehaviour { public float PowerGeneratedWatts = 500f; }
    public class AutomatedFactoryMachine : MonoBehaviour { public float RequiredWatts = 250f, AvailableWatts = 0f; }
}
