using UnityEngine;
public static class Eid2
{
    public static string Go()
    {
        var go = Object.FindAnyObjectByType<PlayerController>().gameObject;
        var o = Resources.EntityIdToObject(go.GetEntityId());
        return $"runtimeLookup={(o != null ? o.name : "null")} none={EntityId.None}";
    }
}
