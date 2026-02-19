using HarmonyLib;
using StardewModdingAPI;
using System.Reflection;
using System.Reflection.Emit;

namespace AthleticSkillShutUp
{
    public class ModEntry : Mod
    {
        /// <summary>Monitoring and logging for the mod.</summary>
        public static IMonitor LogMonitor { get; internal set; } = null!;
        public override void Entry(IModHelper helper)
        {
            LogMonitor = Monitor;
            Harmony harmony = new(ModManifest.UniqueID);

            harmony.Patch(
                original: AccessTools.Method("AthleticSkill.Core.Patches.ToolExpPatch:Postfix"),
                transpiler: new HarmonyMethod(typeof(ModEntry), nameof(ToolExpPatchPostfixTranspiler))
            );
        }

        private static IEnumerable<CodeInstruction> ToolExpPatchPostfixTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            try
            {
                MethodInfo DebugInfo = AccessTools.Method("MoonShared.Attributes.Log:Debug");
                MethodInfo TraceInfo = AccessTools.Method("MoonShared.Attributes.Log:Trace");

                CodeMatcher matcher = new(instructions);

                while (matcher.MatchStartForward(new CodeMatch(OpCodes.Call, DebugInfo)).Remaining > 0)
                {
                    matcher.SetOperandAndAdvance(TraceInfo);
                }

                return matcher.InstructionEnumeration();
            }
            catch (Exception ex)
            {
                LogMonitor.Log($"Failed in {nameof(ToolExpPatchPostfixTranspiler)}:\n{ex}", LogLevel.Error);
                return instructions;
            }
        }
    }
}
