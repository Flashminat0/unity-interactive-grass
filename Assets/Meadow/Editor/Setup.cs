using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class MeadowSetup
{
    const string Folder = "Assets/Meadow/";

    static Material Paint(string name, Color color)
    {
        string path = Folder + name + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat) return mat;
        mat = new Material(Shader.Find(name == "Ground" ? "Meadow/Ground" : "Universal Render Pipeline/Lit"));
        if (name != "Ground") mat.SetColor("_BaseColor", color);
        if (name != "Ground") mat.SetFloat("_Smoothness", 0.08f);
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    [MenuItem("Tools/Meadow/Create demo scene")]
    public static void Create()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string mask = Folder + "Tuft.png";
        var importer = (TextureImporter)AssetImporter.GetAtPath(mask);
        importer.textureType = TextureImporterType.Default;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cam = new GameObject("Main Camera").AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.orthographic = true;
        cam.orthographicSize = 2.05f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color32(191, 213, 153, 255);
        cam.transform.rotation = Quaternion.Euler(36, 0, 0);
        cam.transform.position = Vector3.up * 0.52f - cam.transform.forward * 10;
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.transform.rotation = Quaternion.Euler(53, -35, 0);
        sun.intensity = 1.12f;
        sun.shadows = LightShadows.Soft;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.6f, 0.65f, 0.7f);
        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Ground";
        floor.transform.localScale = Vector3.one * 4;
        floor.GetComponent<Renderer>().sharedMaterial = Paint("Ground", new Color32(110, 151, 61, 255));
        var capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        capsule.name = "Player";
        capsule.transform.position = new Vector3(-1, 1, 0);
        capsule.GetComponent<Renderer>().sharedMaterial = Paint("Player", new Color32(218, 72, 37, 255));
        capsule.AddComponent<Walk>();
        var feet = new GameObject("Feet").transform;
        feet.SetParent(capsule.transform, false);
        feet.localPosition = Vector3.down;
        var grass = AssetDatabase.LoadAssetAtPath<Material>(Folder + "Grass.mat");
        if (!grass)
        {
            grass = new Material(Shader.Find("Meadow/Grass"));
            grass.SetTexture("_Mask", AssetDatabase.LoadAssetAtPath<Texture2D>(mask));
            AssetDatabase.CreateAsset(grass, Folder + "Grass.mat");
        }
        var patch = new GameObject("Meadow").AddComponent<Meadow>();
        patch.feet = feet;
        patch.GetComponent<MeshRenderer>().sharedMaterial = grass;
        patch.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        EditorSceneManager.SaveScene(scene, AssetDatabase.GenerateUniqueAssetPath(Folder + "Demo.unity"));
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = patch.gameObject;
        if (SceneView.lastActiveSceneView)
            SceneView.lastActiveSceneView.LookAt(Vector3.zero, cam.transform.rotation, 3, true, true);
    }
}
