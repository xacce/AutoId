#if UNITY_EDITOR
using UnityEditor;

namespace AutoId
{
    public class AutoIDProcessor : AssetPostprocessor
    {
        static void OnPostprocessAllAssets(
            string[] importedAssets,
            string[] deletedAssets,
            string[] movedAssets,
            string[] movedFromAssetPaths)
        {
            foreach (string path in importedAssets)
            {
                if (!path.EndsWith(".asset")) continue;

                BaseAutoIdSo obj = AssetDatabase.LoadAssetAtPath<BaseAutoIdSo>(path);
                if (obj == null) continue;
                if (obj.id > 0) continue;
                var so = new SerializedObject(obj);
                var idProp = so.FindProperty("id_s");
                int newId = AutoIDRegistry.GetNextID(obj);
                idProp.intValue = newId;
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(obj);
            }
        }
    }
}
#endif