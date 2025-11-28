using HarmonyLib;
using MadFellows;
using UnityEngine;

namespace AaeroResolutionUnlocker;

public class ResolutionUnlocker
{
    [HarmonyPatch(typeof(Platform), "Platform_UpdateGraphicalQuality")]
    [HarmonyPrefix]
    public static void Platform_UpdateGraphicalQuality()
    {
        Screen.SetResolution(Plugin.ConfigWidth.Value, Plugin.ConfigHeight.Value, Plugin.ConfigFullscreen.Value);
    }
}