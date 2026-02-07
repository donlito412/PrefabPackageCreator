using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

/// <summary>
/// Prefab Package Creator - Bundle prefabs for Asset Store
/// Version 1.0 | Professional Asset Packaging Tool
/// </summary>
public class PrefabPackageCreator : EditorWindow
{
    private List<GameObject> selectedPrefabs = new List<GameObject>();
    private string packageName = "MyAssetPack";
    private string packageVersion = "1.0";
    private string authorName = "";
    private bool includeMaterials = true;
    private bool includeTextures = true;
    private bool generatePreviews = true;
    private bool createDocumentation = true;
    
    private Vector2 scrollPosition;
    private Vector2 prefabScrollPosition;
    
    [MenuItem("Tools/Prefab Package Creator")]
    public static void ShowWindow()
    {
        PrefabPackageCreator window = GetWindow<PrefabPackageCreator>("Prefab Packager");
        window.minSize = new Vector2(400, 500);
    }
    
    private void OnGUI()
    {
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
        
        // Header
        GUIStyle headerStyle = new GUIStyle(EditorStyles.boldLabel);
        headerStyle.fontSize = 18;
        headerStyle.alignment = TextAnchor.MiddleCenter;
        
        EditorGUILayout.Space(10);
        GUILayout.Label("📦 PREFAB PACKAGE CREATOR", headerStyle);
        GUILayout.Label("Bundle & Export Prefabs for Asset Store", EditorStyles.centeredGreyMiniLabel);
        EditorGUILayout.Space(10);
        
        // Package Info Section
        GUILayout.Label("📋 Package Information", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical("box");
        
        packageName = EditorGUILayout.TextField("Package Name", packageName);
        packageVersion = EditorGUILayout.TextField("Version", packageVersion);
        authorName = EditorGUILayout.TextField("Author", authorName);
        
        EditorGUILayout.EndVertical();
        
        EditorGUILayout.Space(10);
        
        // Options Section
        GUILayout.Label("⚙️ Export Options", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical("box");
        
        includeMaterials = EditorGUILayout.Toggle("Include Materials", includeMaterials);
        includeTextures = EditorGUILayout.Toggle("Include Textures", includeTextures);
        generatePreviews = EditorGUILayout.Toggle("Generate Preview Images", generatePreviews);
        createDocumentation = EditorGUILayout.Toggle("Create Documentation", createDocumentation);
        
        EditorGUILayout.EndVertical();
        
        EditorGUILayout.Space(10);
        
        // Prefab Selection Section
        GUILayout.Label("🎮 Selected Prefabs (" + selectedPrefabs.Count + ")", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical("box");
        
        // Drop area
        Rect dropArea = GUILayoutUtility.GetRect(0, 60, GUILayout.ExpandWidth(true));
        GUI.Box(dropArea, "Drag & Drop Prefabs Here\nor Select from Project");
        
        HandleDragAndDrop(dropArea);
        
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("+ Add Selected", GUILayout.Height(25)))
        {
            AddSelectedPrefabs();
        }
        if (GUILayout.Button("Clear All", GUILayout.Height(25)))
        {
            selectedPrefabs.Clear();
        }
        EditorGUILayout.EndHorizontal();
        
        // List selected prefabs
        if (selectedPrefabs.Count > 0)
        {
            EditorGUILayout.Space(5);
            prefabScrollPosition = EditorGUILayout.BeginScrollView(prefabScrollPosition, GUILayout.Height(100));
            
            for (int i = selectedPrefabs.Count - 1; i >= 0; i--)
            {
                EditorGUILayout.BeginHorizontal();
                
                if (selectedPrefabs[i] != null)
                {
                    EditorGUILayout.ObjectField(selectedPrefabs[i], typeof(GameObject), false);
                    if (GUILayout.Button("X", GUILayout.Width(25)))
                    {
                        selectedPrefabs.RemoveAt(i);
                    }
                }
                else
                {
                    selectedPrefabs.RemoveAt(i);
                }
                
                EditorGUILayout.EndHorizontal();
            }
            
            EditorGUILayout.EndScrollView();
        }
        
        EditorGUILayout.EndVertical();
        
        EditorGUILayout.Space(15);
        
        // Action Buttons
        GUILayout.Label("🚀 Actions", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical("box");
        
        GUI.backgroundColor = new Color(0.3f, 0.8f, 0.3f);
        if (GUILayout.Button("📦 CREATE PACKAGE FOLDER", GUILayout.Height(40)))
        {
            CreatePackageFolder();
        }
        GUI.backgroundColor = Color.white;
        
        EditorGUILayout.Space(5);
        
        GUI.backgroundColor = new Color(0.4f, 0.6f, 0.9f);
        if (GUILayout.Button("📸 Generate Preview Images", GUILayout.Height(30)))
        {
            GeneratePreviewImages();
        }
        GUI.backgroundColor = Color.white;
        
        if (GUILayout.Button("📄 Generate Documentation", GUILayout.Height(30)))
        {
            GenerateDocumentation();
        }
        
        EditorGUILayout.Space(5);
        
        GUI.backgroundColor = new Color(0.9f, 0.7f, 0.2f);
        if (GUILayout.Button("📤 EXPORT AS UNITY PACKAGE", GUILayout.Height(40)))
        {
            ExportUnityPackage();
        }
        GUI.backgroundColor = Color.white;
        
        EditorGUILayout.EndVertical();
        
        EditorGUILayout.Space(20);
        EditorGUILayout.EndScrollView();
    }
    
    private void HandleDragAndDrop(Rect dropArea)
    {
        Event evt = Event.current;
        
        if (evt.type == EventType.DragUpdated || evt.type == EventType.DragPerform)
        {
            if (!dropArea.Contains(evt.mousePosition)) return;
            
            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
            
            if (evt.type == EventType.DragPerform)
            {
                DragAndDrop.AcceptDrag();
                
                foreach (Object obj in DragAndDrop.objectReferences)
                {
                    if (obj is GameObject go)
                    {
                        string path = AssetDatabase.GetAssetPath(go);
                        if (path.EndsWith(".prefab") && !selectedPrefabs.Contains(go))
                        {
                            selectedPrefabs.Add(go);
                        }
                    }
                }
            }
            
            evt.Use();
        }
    }
    
    private void AddSelectedPrefabs()
    {
        foreach (Object obj in Selection.objects)
        {
            if (obj is GameObject go)
            {
                string path = AssetDatabase.GetAssetPath(go);
                if (path.EndsWith(".prefab") && !selectedPrefabs.Contains(go))
                {
                    selectedPrefabs.Add(go);
                }
            }
        }
    }
    
    private void CreatePackageFolder()
    {
        if (string.IsNullOrEmpty(packageName))
        {
            EditorUtility.DisplayDialog("Error", "Please enter a package name!", "OK");
            return;
        }
        
        string basePath = "Assets/_ExportedPackages/" + packageName;
        
        // Create folder structure
        CreateFolder(basePath);
        CreateFolder(basePath + "/Prefabs");
        CreateFolder(basePath + "/Materials");
        CreateFolder(basePath + "/Textures");
        CreateFolder(basePath + "/Previews");
        CreateFolder(basePath + "/Documentation");
        
        // Copy prefabs and dependencies
        HashSet<string> processedAssets = new HashSet<string>();
        
        foreach (GameObject prefab in selectedPrefabs)
        {
            if (prefab == null) continue;
            
            string prefabPath = AssetDatabase.GetAssetPath(prefab);
            string destPath = basePath + "/Prefabs/" + Path.GetFileName(prefabPath);
            
            AssetDatabase.CopyAsset(prefabPath, destPath);
            processedAssets.Add(prefabPath);
            
            // Get dependencies
            string[] dependencies = AssetDatabase.GetDependencies(prefabPath);
            
            foreach (string dep in dependencies)
            {
                if (processedAssets.Contains(dep)) continue;
                processedAssets.Add(dep);
                
                if (includeMaterials && dep.EndsWith(".mat"))
                {
                    string matDest = basePath + "/Materials/" + Path.GetFileName(dep);
                    AssetDatabase.CopyAsset(dep, matDest);
                }
                
                if (includeTextures && (dep.EndsWith(".png") || dep.EndsWith(".jpg") || dep.EndsWith(".tga")))
                {
                    string texDest = basePath + "/Textures/" + Path.GetFileName(dep);
                    AssetDatabase.CopyAsset(dep, texDest);
                }
            }
        }
        
        AssetDatabase.Refresh();
        
        Debug.Log("✅ Created package folder: " + basePath);
        EditorUtility.DisplayDialog("Success!", 
            "Package folder created at:\n" + basePath + "\n\n" +
            "Prefabs: " + selectedPrefabs.Count + "\n" +
            "Dependencies copied.", "OK");
        
        // Select the folder
        Object folder = AssetDatabase.LoadAssetAtPath<Object>(basePath);
        Selection.activeObject = folder;
        EditorGUIUtility.PingObject(folder);
    }
    
    private void CreateFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            string parent = Path.GetDirectoryName(path).Replace("\\", "/");
            string folderName = Path.GetFileName(path);
            
            if (!AssetDatabase.IsValidFolder(parent))
            {
                CreateFolder(parent);
            }
            
            AssetDatabase.CreateFolder(parent, folderName);
        }
    }
    
    private void GeneratePreviewImages()
    {
        if (selectedPrefabs.Count == 0)
        {
            EditorUtility.DisplayDialog("No Prefabs", "Add prefabs first!", "OK");
            return;
        }
        
        string previewPath = "Assets/_ExportedPackages/" + packageName + "/Previews";
        CreateFolder(previewPath);
        
        int count = 0;
        foreach (GameObject prefab in selectedPrefabs)
        {
            if (prefab == null) continue;
            
            Texture2D preview = AssetPreview.GetAssetPreview(prefab);
            if (preview != null)
            {
                byte[] bytes = preview.EncodeToPNG();
                string filePath = previewPath + "/" + prefab.name + "_preview.png";
                File.WriteAllBytes(Application.dataPath + "/../" + filePath, bytes);
                count++;
            }
        }
        
        AssetDatabase.Refresh();
        Debug.Log("✅ Generated " + count + " preview images!");
        EditorUtility.DisplayDialog("Previews Generated", "Created " + count + " preview images.", "OK");
    }
    
    private void GenerateDocumentation()
    {
        string docPath = "Assets/_ExportedPackages/" + packageName + "/Documentation";
        CreateFolder(docPath);
        
        string readme = "# " + packageName + "\n\n";
        readme += "**Version:** " + packageVersion + "\n";
        readme += "**Author:** " + authorName + "\n\n";
        readme += "## Contents\n\n";
        readme += "This package contains " + selectedPrefabs.Count + " prefabs:\n\n";
        
        foreach (GameObject prefab in selectedPrefabs)
        {
            if (prefab != null)
            {
                readme += "- **" + prefab.name + "**\n";
            }
        }
        
        readme += "\n## Installation\n\n";
        readme += "1. Import this package into your Unity project\n";
        readme += "2. Find prefabs in the Prefabs folder\n";
        readme += "3. Drag and drop into your scene\n\n";
        readme += "## Support\n\n";
        readme += "For questions and support, contact the author.\n";
        
        string filePath = Application.dataPath + "/../" + docPath + "/README.md";
        File.WriteAllText(filePath, readme);
        
        AssetDatabase.Refresh();
        Debug.Log("✅ Documentation generated!");
        EditorUtility.DisplayDialog("Documentation Created", "README.md created in Documentation folder.", "OK");
    }
    
    private void ExportUnityPackage()
    {
        string packagePath = "Assets/_ExportedPackages/" + packageName;
        
        if (!AssetDatabase.IsValidFolder(packagePath))
        {
            EditorUtility.DisplayDialog("Create Package First", 
                "Please click 'CREATE PACKAGE FOLDER' first to organize your assets.", "OK");
            return;
        }
        
        string exportPath = EditorUtility.SaveFilePanel(
            "Export Unity Package",
            "",
            packageName + "_v" + packageVersion + ".unitypackage",
            "unitypackage"
        );
        
        if (string.IsNullOrEmpty(exportPath)) return;
        
        AssetDatabase.ExportPackage(packagePath, exportPath, ExportPackageOptions.Recurse);
        
        Debug.Log("✅ Package exported: " + exportPath);
        EditorUtility.DisplayDialog("Export Complete!", 
            "Unity package exported successfully!\n\n" + exportPath, "OK");
    }
}
