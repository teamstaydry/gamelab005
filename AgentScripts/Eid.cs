using UnityEngine;
public static class Eid
{
    public static string Go()
    {
        var go = Object.FindAnyObjectByType<PlayerController>().gameObject;
        var id = go.GetEntityId();
        return $"type={id.GetType().FullName} value={id} lookup={(UnityEditor.EditorUtility.EntityIdToObject(id) != null)}";
    }
}
