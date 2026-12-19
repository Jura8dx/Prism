using System;
using System.Runtime.CompilerServices;

namespace Prism.UI.Extensions
{
    public static class EnumExtensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe bool HasFlagFast<T>(this T e, T flag) where T : unmanaged, Enum
        {
            // byte
            if(sizeof(T) == sizeof(byte))
            {
                byte v1 = Unsafe.As<T, byte>(ref e);
                byte v2 = Unsafe.As<T, byte>(ref flag);
                return (v1 & v2) == v2;
            }

            // int16
            if(sizeof(T) == sizeof(short))
            {
                short v1 = Unsafe.As<T, short>(ref e);
                short v2 = Unsafe.As<T, short>(ref flag);
                return (v1 & v2) == v2;
            }

            // int32
            if(sizeof(T) == sizeof(int))
            {
                int v1 = Unsafe.As<T, int>(ref e);
                int v2 = Unsafe.As<T, int>(ref flag);
                return (v1 & v2) == v2;
            }

            // int64
            if(sizeof(T) == sizeof(long))
            {
                long v1 = Unsafe.As<T, long>(ref e);
                long v2 = Unsafe.As<T, long>(ref flag);
                return (v1 & v2) == v2;
            }

            throw new ArgumentException($"Invalid enum type provided: {typeof(T)}");
        }
    }
}
