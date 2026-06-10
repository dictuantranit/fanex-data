namespace Fanex.Data
{
    using System;
    using System.Reflection;
    using System.Reflection.Emit;

    internal static class FieldInfoExtensions
    {
        /// <summary>
        /// Lambda expressions cannot write readonly fields so emit must be used instead.
        /// </summary>
        public static Action<object, object> GetSetter(this FieldInfo fieldInfo)
        {
            var setMethod = new DynamicMethod(
                fieldInfo.Name,
                typeof(void),
                new[] { typeof(object), typeof(object) },
                fieldInfo.DeclaringType);
            var generator = setMethod.GetILGenerator();
            var local = generator.DeclareLocal(fieldInfo.DeclaringType);

            generator.Emit(OpCodes.Ldarg_0);
            generator.Emit(OpCodes.Castclass, fieldInfo.DeclaringType);
            generator.Emit(OpCodes.Stloc_0, local);
            generator.Emit(OpCodes.Ldloc_0, local);
            generator.Emit(OpCodes.Ldarg_1);

            generator.Emit(
                fieldInfo.FieldType.IsValueType ? OpCodes.Unbox_Any : OpCodes.Castclass,
                fieldInfo.FieldType);

            generator.Emit(OpCodes.Stfld, fieldInfo);
            generator.Emit(OpCodes.Ret);

            return setMethod.CreateDelegate(typeof(Action<object, object>)) as Action<object, object>;
        }
    }
}