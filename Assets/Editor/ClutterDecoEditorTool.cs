using UnityEngine;
using UnityEditor;

public class ClutterDecoEditorTool : EditorWindow
{
    /// should be passed in the OnGUI method ///
    

    GameObject spawnedObject, targetObject;
    int amount, objectID;
    float range;
    bool randX, randY, randZ;

    /// not passed in OnGUI ///

    GameObject justSpawned;

    // used to store transform.position values
    Vector3 pos;

    // this is used to randomize the position of the spawned object
    Vector3 addedPos;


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

        EditorGUILayout.LabelField("A number that will be appended to the end of");
        EditorGUILayout.LabelField("spawned object(s) name. Reset when spawning");
        EditorGUILayout.LabelField("a new type of object");
        objectID = EditorGUILayout.IntField("Object ID", objectID);
        
        amount = EditorGUILayout.IntField("Amount Spawned", amount);
        range = EditorGUILayout.FloatField("Range", range);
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
        for (int i = 0; i < amount; i++) {
            justSpawned = Instantiate(spawnedObject) as GameObject;
            
            // setting the newly spawned object's name to it's name, plus the object ID
            justSpawned.name = spawnedObject.name + " " + objectID;

            justSpawned.transform.position = targetObject.transform.position;

            pos = justSpawned.transform.position;

            randomizePosition();

            while (Vector3.Distance(targetObject.transform.position, pos) > range)
            {
                pos = justSpawned.transform.position;
                randomizePosition();
            }

            justSpawned.transform.position = pos;
            objectID += 1;
        }
    }

    void randomizePosition()
    {
        if (randX)
        {
            pos.x += Random.Range(range, -range);
        }
        if (randY)
        {
            pos.y += Random.Range(range, -range);
        }
        if (randZ)
        {
            pos.z += Random.Range(range, -range);
        }
    }
}
