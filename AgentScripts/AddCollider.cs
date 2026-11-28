using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class AddCollider
{
    public static string Go()
    {
        var erika = GameObject.Find("Erika Archer");
        var col = erika.GetComponent<CapsuleCollider>(); if (col == null) col = erika.AddComponent<CapsuleCollider>();
        col.center = new Vector3(0, 0.9f, 0); col.radius = 0.3f; col.height = 1.8f;
        var rb = erika.GetComponent<Rigidbody>(); if (rb == null) rb = erika.AddComponent<Rigidbody>();
        rb.isKinematic = true; rb.useGravity = false;
        EditorSceneManager.MarkSceneDirty(erika.scene); EditorSceneManager.SaveScene(erika.scene);
        return "ok";
    }
}
