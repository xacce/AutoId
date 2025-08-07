#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;

namespace AutoId
{
    [InitializeOnLoad]
    public static class AutoIDRegistry
    {
        private static Dictionary<Type, int> lastIDs = new Dictionary<Type, int>();

        static AutoIDRegistry()
        {
            LoadAllExistingIDs();
        }

        private static void LoadAllExistingIDs()
        {
            string[] allAssets = AssetDatabase.FindAssets("t:BaseAutoIdSo");
            foreach (string guid in allAssets)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var obj = AssetDatabase.LoadAssetAtPath<BaseAutoIdSo>(path);
                if (obj == null) continue;

                var type = obj.GetIdGroupType();


                if (!lastIDs.ContainsKey(type) || obj.id > lastIDs[type])
                    lastIDs[type] = obj.id;
            }
        }

        public static int GetNextID(BaseAutoIdSo type)
        {
            if (!lastIDs.TryGetValue(type.GetIdGroupType(), out int current))
                current = 0;

            current++;
            lastIDs[type.GetIdGroupType()] = current;
            return current;
        }
    }
}
#endif