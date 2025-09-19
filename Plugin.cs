using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using System.Reflection;
using UnityEngine;

namespace LocalClocks
{
    [BepInPlugin(PLUGIN_ID, PLUGIN_NAME, PLUGIN_VERSION)]
    //[BepInDependency("com.app24.sailwindmoddinghelper", "2.0.3")]
    public class Plugin : BaseUnityPlugin
    {
        public const string PLUGIN_ID = "com.nandbrew.LocalClocks";
        public const string PLUGIN_NAME = "Local Clocks";
        public const string PLUGIN_VERSION = "0.0.1";

        //--settings--
        internal static ConfigEntry<bool> startLocal;
        internal static ConfigEntry<KeyCode> modifier;

        private void Awake()
        {
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), PLUGIN_ID);

            startLocal = Config.Bind("Settings", "Clocks Start Local", true, new ConfigDescription("New clocks start out set to local time before"));
            modifier = Config.Bind("Settings", "Clock adjust modifier", KeyCode.LeftAlt, new ConfigDescription("Hold this key and scroll to set a clock"));
        }
    }
}
