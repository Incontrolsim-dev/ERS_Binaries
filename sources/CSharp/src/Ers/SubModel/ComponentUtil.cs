using Ers.Engine;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Ers
{
    public class ComponentUtil
    {
        public static unsafe Ref<T> CreateComponentRef<T>(IntPtr componentPtr)
            where T : unmanaged, IDACComponent
        {
            T* ptr = (T*)(void*)componentPtr;
            return new Ref<T>(ref * ptr);
        }

        public static T GetScriptBehavior<T>(IntPtr handlePtr)
        {
            var handle = GCHandle.FromIntPtr(handlePtr);
            object? o  = handle.Target;
            Debug.Assert(o != null);
            return (T)o;
        }
    }
}
