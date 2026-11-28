using BepInEx;

namespace Clock
{
    [BepInPlugin("fr.exemple.clock", "Clock", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            Logger.LogInfo("Clock est chargé !");
        }
    }
}