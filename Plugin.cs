using System.Reflection;
using BepInEx;
using HarmonyLib;

namespace industries._5505.tesinormed.HideVersion;

[BepInAutoPlugin]
public partial class HideVersion : BaseUnityPlugin
{
	private void Awake()
	{
		Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly());
	}
}
