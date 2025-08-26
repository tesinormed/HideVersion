using HarmonyLib;

namespace industries._5505.tesinormed.HideVersion.Patches;

[HarmonyPatch(typeof(VersionString), nameof(VersionString.Start))]
public class VersionString_Start_Patch
{
	public static void Postfix(ref VersionString __instance)
	{
		__instance.m_text.enabled = false;
	}
}
