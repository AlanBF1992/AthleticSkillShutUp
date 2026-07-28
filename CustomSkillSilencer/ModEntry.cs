using HarmonyLib;
using StardewModdingAPI;
using System.Reflection;
using System.Reflection.Emit;

namespace CustomSkillSilencer
{
    public class ModEntry : Mod
    {
        /// <summary>Monitoring and logging for the mod.</summary>
        public static IMonitor LogMonitor { get; internal set; } = null!;

        public override void Entry(IModHelper helper)
        {
            LogMonitor = Monitor;
            Harmony harmony = new(ModManifest.UniqueID);

            if (helper.ModRegistry.IsLoaded("moonslime.AthleticSkill"))
            {
                harmony.Patch(
                    original: AccessTools.Method("AthleticSkill.Core.Patches.ToolExpPatch:Postfix"),
                    transpiler: new HarmonyMethod(typeof(ModEntry), nameof(ToolExpPatchPostfixTranspiler))
                );
                LogMonitor.Log("Athletic Skill Silenced", LogLevel.Info);
            }
        }

        private static IEnumerable<CodeInstruction> ToolExpPatchPostfixTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            try
            {
                Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == "AthleticSkill")!;
                Type logType = assembly.GetType("MoonShared.Attributes.Log")!;

                MethodInfo DebugInfo = AccessTools.Method(logType, "Debug");
                MethodInfo TraceInfo = AccessTools.Method(logType, "Trace");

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
