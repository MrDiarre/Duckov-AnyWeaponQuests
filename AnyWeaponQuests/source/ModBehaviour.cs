using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using Duckov.Quests.Tasks;
using HarmonyLib;
using UnityEngine;

[assembly: AssemblyVersion("1.0.0.0")]

namespace AnyWeaponQuests
{
    public sealed class ModBehaviour : Duckov.Modding.ModBehaviour
    {
        private const string Owner = "local.duckov.anyweaponquests";
        private const string Tag = "[AnyWeaponQuests] ";
        private static readonly Type TaskType = typeof(QuestTask_KillCount);
        private Harmony patches;

        private void OnEnable()
        {
            if (patches != null) return;
            try
            {
                var field = AccessTools.DeclaredField(TaskType, "withWeapon");
                if (field == null || field.IsStatic || field.FieldType != typeof(bool))
                    throw new MissingFieldException(TaskType.FullName, "withWeapon");

                var target = AccessTools.DeclaredMethod(TaskType, "Health_OnDead");
                if (target == null || target.IsStatic || target.ReturnType != typeof(void))
                    throw new MissingMethodException(TaskType.FullName, "Health_OnDead");

                patches = new Harmony(Owner);
                Apply(target);
                Debug.Log(Tag + "Weapon check disabled for kill quests.");
                // Duckov composes its generic objective text separately from kill credit.
                TryDisplay("get_weaponName");
                TryDisplay("get_ExtraDescriptsions"); // Spelling in Duckov's API.
            }
            catch (Exception ex)
            {
                Debug.LogError(Tag + "Could not enable the kill quest patch. " + ex);
                OnDisable();
            }
        }

        private void Apply(MethodInfo method)
        {
            patches.Patch(method, transpiler: new HarmonyMethod(
                typeof(ModBehaviour), nameof(IgnoreWeaponFlag)));
        }

        private void TryDisplay(string getter)
        {
            try
            {
                var method = AccessTools.DeclaredMethod(TaskType, getter);
                if (method == null) throw new MissingMethodException(TaskType.FullName, getter);
                Apply(method);
            }
            catch (Exception ex)
            {
                Debug.LogWarning(Tag + "Quest text may still mention a weapon. " + ex.Message);
            }
        }

        private void OnDisable()
        {
            if (patches == null) return;
            try
            {
                patches.UnpatchAll(Owner);
                patches = null;
                Debug.Log(Tag + "Weapon rules restored.");
            }
            catch (Exception ex)
            {
                Debug.LogError(Tag + "Restart Duckov with this mod disabled. " + ex);
            }
        }

        // Match a single read of the quest flag. The replacement consumes the same
        // receiver and returns the same type, preserving labels and exception blocks.
        // No writes to the quest, damage event, weapon or save data are needed.
        private static IEnumerable<CodeInstruction> IgnoreWeaponFlag(
            IEnumerable<CodeInstruction> instructions, MethodBase __originalMethod)
        {
            var code = new List<CodeInstruction>(instructions);
            var flag = AccessTools.DeclaredField(TaskType, "withWeapon");
            var reads = code.FindAll(i => i.opcode == OpCodes.Ldfld && Equals(i.operand, flag));
            if (reads.Count != 1)
                throw new InvalidOperationException("Unexpected withWeapon reads in " +
                    __originalMethod.Name + " (" + reads.Count + ").");
            reads[0].opcode = OpCodes.Call;
            reads[0].operand = AccessTools.DeclaredMethod(typeof(ModBehaviour), nameof(RequiresWeapon));
            return code;
        }

        private static bool RequiresWeapon(QuestTask_KillCount task) { return false; }
    }
}
