using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

[System.Serializable]
public class FrameRect
{
    public int x, y, w, h;
}

[System.Serializable]
public class Frame
{
    public string filename;
    public FrameRect frame;
    public int duration;
}

[System.Serializable]
public class AsepriteJSON
{
    public Frame[] frames;
}

public class AsepriteImporterEditor : EditorWindow
{
    public Texture2D spriteSheet;
    public TextAsset jsonFile;

    [MenuItem("Tools/Aseprite Importer")]
    static void Init()
    {
        GetWindow<AsepriteImporterEditor>("Aseprite Importer").Show();
    }

    void OnGUI()
    {
        GUILayout.Label("Aseprite Importer", EditorStyles.boldLabel);

        spriteSheet = (Texture2D)EditorGUILayout.ObjectField("Sprite Sheet", spriteSheet, typeof(Texture2D), false);
        jsonFile = (TextAsset)EditorGUILayout.ObjectField("JSON File", jsonFile, typeof(TextAsset), false);

        if (GUILayout.Button("Import Sprites"))
        {
            ImportSprites();
        }
    }

    void ImportSprites()
    {
        if (spriteSheet == null || jsonFile == null)
        {
            Debug.LogError("Sprite Sheet or JSON missing!");
            return;
        }

        string path = AssetDatabase.GetAssetPath(spriteSheet);
        if (string.IsNullOrEmpty(path))
        {
            Debug.LogError("Sprite Sheet must be an asset in the project (saved as PNG in Assets folder).");
            return;
        }

        TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null)
        {
            Debug.LogError("Failed to get TextureImporter for the selected sprite sheet.");
            return;
        }

        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Multiple;

        AsepriteJSON jsonData = JsonUtility.FromJson<AsepriteJSON>(jsonFile.text);
        List<SpriteMetaData> metas = new List<SpriteMetaData>();

        foreach (Frame f in jsonData.frames)
        {
            // Проверка и корректировка прямоугольника
            int x = Mathf.Clamp(f.frame.x, 0, spriteSheet.width - 1);
            int y = Mathf.Clamp(f.frame.y, 0, spriteSheet.height - 1);
            int w = Mathf.Clamp(f.frame.w, 0, spriteSheet.width - x);
            int h = Mathf.Clamp(f.frame.h, 0, spriteSheet.height - y);

            if (w <= 0 || h <= 0)
            {
                Debug.LogWarning($"Skipped frame '{f.filename}' because width or height is zero after clamping.");
                continue;
            }

            // Убираем # и пробелы из имени
            string safeName = f.filename.Replace("#", "").Replace(" ", "_");
            safeName = System.IO.Path.GetFileNameWithoutExtension(safeName);

            SpriteMetaData meta = new SpriteMetaData();
            meta.name = safeName;
            meta.rect = new Rect(x, spriteSheet.height - y - h, w, h); // Unity координаты
            meta.pivot = new Vector2(0.5f, 0.5f);

            metas.Add(meta);
        }

        // Применяем спрайты к TextureImporter
        ti.spritesheet = metas.ToArray();
        EditorUtility.SetDirty(ti); // помечаем как изменённый
        ti.SaveAndReimport();        // пересобираем Asset и применяем имена спрайтов

        Debug.Log($"Imported {metas.Count} sprites from JSON.");
    }
}
