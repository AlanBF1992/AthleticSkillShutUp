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

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type? logType = assembly.GetType("MoonShared.Attributes.Log");
                if (logType != null)
                {
                    MethodInfo? debugMethod = logType.GetMethod("Debug");
                    if (debugMethod is not null)
                    {
                        Console.WriteLine("Acá aparece compare: " + assembly.FullName);
                    }
                }
            }

            if (helper.ModRegistry.IsLoaded("moonslime.AthleticSkill"))
            {
                harmony.Patch(
                    original: AccessTools.Method("AthleticSkill.Core.Patches.ToolExpPatch:Postfix"),
                    transpiler: new HarmonyMethod(typeof(ModEntry), nameof(ToolExpPatchPostfixTranspiler))
                );
                LogMonitor.Log("Athletic Skill Silenced", LogLevel.Info);
            }

            if (helper.ModRegistry.IsLoaded("moonslime.LuckSkill"))
            {
                harmony.Patch(
                    original: AccessTools.Method("LuckSkill.Core.Events:TimeChanged"),
                    transpiler: new HarmonyMethod(typeof(ModEntry), nameof(TimeChangedTranspiler))
                );
                LogMonitor.Log("Luck Skill Silenced", LogLevel.Info);
            }
        }

        private static IEnumerable<CodeInstruction> ToolExpPatchPostfixTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            try
            {
                Assembly archAssembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == "AthleticSkill")!;
                Type logType = archAssembly.GetType("MoonShared.Attributes.Log")!;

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

        private static IEnumerable<CodeInstruction> TimeChangedTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            try
            {
                Assembly archAssembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == "LuckSkill")!;
                Type logType = archAssembly.GetType("MoonShared.Attributes.Log")!;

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
                LogMonitor.Log($"Failed in {nameof(TimeChangedTranspiler)}:\n{ex}", LogLevel.Error);
                return instructions;
            }
        }
    }
}
