using System;
using System.Reflection;
using MonoMod.Cil;
using Terraria.ModLoader;

namespace OverhealthMod.Utils;

/// <summary>
/// Contains methods for quickly editing methods using MonoMod.
/// </summary>
public static class QuickIL
{
    public static void EditMethod<T>(string methodName, ILContext.Manipulator manipulator) =>
        EditMethod(typeof(T).GetMethod(methodName), manipulator);

    public static void EditMethod<T>(string methodName, BindingFlags bindingFlags, ILContext.Manipulator manipulator) =>
        EditMethod(typeof(T).GetMethod(methodName, bindingFlags), manipulator);

    public static void EditMethod(Type type, string methodName, ILContext.Manipulator manipulator) =>
        EditMethod(type.GetMethod(methodName), manipulator);

    public static void EditMethod(Assembly assembly, string typeFullName, string methodName, ILContext.Manipulator manipulator) =>
        EditMethod(assembly.GetType(typeFullName).GetMethod(methodName), manipulator);

    public static void EditMethod(MethodInfo methodInfo, ILContext.Manipulator manipulator)
    {
        if (methodInfo == null)
            throw new NullReferenceException("Method not found");

        try
        {
            MonoModHooks.Modify(methodInfo, manipulator);
        }
        catch (InvalidProgramException ipe)
        {
            ModLoader.GetMod("OverhealthMod").Logger.Error($"Failed to patch method {methodInfo.Name} of type {methodInfo.DeclaringType.Name} (Mod: {methodInfo.DeclaringType.Assembly.GetName().Name}). If you see this error message, please report to Overhealth author.", ipe);
        }
    }
}
