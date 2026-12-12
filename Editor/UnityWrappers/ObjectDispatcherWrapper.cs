#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RealtimeCSG.UnityWrappers
{
    // UnityEngine.ObjectDispatcher is internal. Upstream reaches it by injecting this folder into SRP Core's
    // GPUDriven assembly (an .asmref), which only works in projects that have SRP Core installed. This version
    // calls it through reflection instead, so it also works in Built-in Render Pipeline projects.
    public class ObjectDispatcher
    {
        static readonly Type        s_DispatcherType    = typeof(Object).Assembly.GetType("UnityEngine.ObjectDispatcher", true);
        static readonly Type        s_TrackingType      = s_DispatcherType.GetNestedType("TransformTrackingType", BindingFlags.Public | BindingFlags.NonPublic);
        static readonly MethodInfo  s_EnableTracking    = s_DispatcherType.GetMethod("EnableTransformTracking", BindingFlags.Public | BindingFlags.Instance, null,
                                                                                     new[] { s_TrackingType, typeof(Type[]) }, null);
        static readonly MethodInfo  s_GetChanges        = s_DispatcherType.GetMethod("GetTransformChangesAndClear", BindingFlags.Public | BindingFlags.Instance, null,
                                                                                     new[] { typeof(Type), s_TrackingType, typeof(bool) }, null);
        static readonly MethodInfo  s_Dispose           = s_DispatcherType.GetMethod("Dispose", BindingFlags.Public | BindingFlags.Instance, null, Type.EmptyTypes, null);

        readonly object _internal = Activator.CreateInstance(s_DispatcherType, true);

        // Wrapped types (values match UnityEngine.ObjectDispatcher.TransformTrackingType)
        public enum TransformTrackingType
        {
            GlobalTRS = 0,
            LocalTRS = 1,
            Hierarchy = 2
        }

        static object Cast(TransformTrackingType type) { return Enum.ToObject(s_TrackingType, (int)type); }

        // Wrapped methods
        public void EnableTransformTracking<T>(TransformTrackingType trackingType) where T : Object
        {
            s_EnableTracking.Invoke(_internal, new object[] { Cast(trackingType), new[] { typeof(T) } });
        }

        public void Dispose()
        {
            s_Dispose.Invoke(_internal, null);
        }

        public Component[] GetTransformChangesAndClear<T>(TransformTrackingType trackingType, bool sortByInstanceID) where T : Object
        {
            return (Component[])s_GetChanges.Invoke(_internal, new object[] { typeof(T), Cast(trackingType), sortByInstanceID });
        }
    }

}
#endif
