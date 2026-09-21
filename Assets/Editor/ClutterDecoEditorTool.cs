using UnityEngine;
using UnityEditor;

public class ClutterDecoEditorTool : EditorWindow
{
    GameObject spawnedObject, targetObject;
    int amount, rangeMax, rangeMin;
    bool randX, randY, randZ;

    [MenuItem("Tools/Decoration/Clutter")]
    public static void openWindow()
    {
        GetWindow<ClutterDecoEditorTool>("Clutter");
    }

    private void OnGUI()
    {
        GUILayout.Label("Decoration Clutter Tool");

        spawnedObject = EditorGUILayout.ObjectField("Spawned Object", spawnedObject, typeof(GameObject), true) as GameObject;
        targetObject = EditorGUILayout.ObjectField("Target Object", targetObject, typeof(GameObject), true) as GameObject;
        amount = EditorGUILayout.IntField("Amount Spawned", amount);
        rangeMax = EditorGUILayout.IntField("Range Max", rangeMax);
        rangeMin = EditorGUILayout.IntField("Range Min", rangeMin);
        randX = EditorGUILayout.Toggle("Randomize X Value", randX);
        randY = EditorGUILayout.Toggle("Randomize Y Value", randY);
        randZ = EditorGUILayout.Toggle("Randomize Z Value", randZ);


        if (GUILayout.Button("Spawn Objects"))
        {
            SpawnObjects();
        }
    }

    void SpawnObjects()
    {
        
    }
}
