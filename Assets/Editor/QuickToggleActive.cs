using UnityEditor;
using UnityEngine;

public class QuickToggleActive
{
    [MenuItem("Tools/Quick Toggle Active %q")] // Ctrl+Q on Windows, Cmd+Q on Mac
    private static void ToggleActive()
    {
        foreach (GameObject obj in Selection.gameObjects)
        {
            Undo.RecordObject(obj, "Toggle Active State");
            obj.SetActive(!obj.activeSelf);
        }
    }
}
