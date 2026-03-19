using UnityEditor;
using UnityEngine;

namespace Project404.Editor
{
    public static class Project404ModelAssetGenerator
    {
        private const string ModelFolder = "Assets/Project404/Art/Models";

        [MenuItem("Project404/Generate Model Assets")]
        public static void GenerateModelAssets()
        {
            EnsureFolder("Assets/Project404/Art");
            EnsureFolder(ModelFolder);

            CreatePrimitiveMeshAsset(PrimitiveType.Cube, $"{ModelFolder}/UIT_BuildingBlock.asset", "UIT_BuildingBlock");
            CreatePrimitiveMeshAsset(PrimitiveType.Cylinder, $"{ModelFolder}/UIT_Column.asset", "UIT_Column");
            CreatePrimitiveMeshAsset(PrimitiveType.Capsule, $"{ModelFolder}/UIT_StudentSilhouette.asset", "UIT_StudentSilhouette");
            CreatePrimitiveMeshAsset(PrimitiveType.Sphere, $"{ModelFolder}/UIT_GlitchOrb.asset", "UIT_GlitchOrb");
            CreatePrimitiveMeshAsset(PrimitiveType.Cube, $"{ModelFolder}/UIT_TerminalConsole.asset", "UIT_TerminalConsole");
            CreatePrimitiveMeshAsset(PrimitiveType.Cube, $"{ModelFolder}/UIT_WindowPanel.asset", "UIT_WindowPanel");
            CreatePrimitiveMeshAsset(PrimitiveType.Cube, $"{ModelFolder}/UIT_Bench.asset", "UIT_Bench");
            CreatePrimitiveMeshAsset(PrimitiveType.Cube, $"{ModelFolder}/UIT_ServerRack.asset", "UIT_ServerRack");
            CreatePrimitiveMeshAsset(PrimitiveType.Sphere, $"{ModelFolder}/UIT_TreeCanopy.asset", "UIT_TreeCanopy");
            CreatePrimitiveMeshAsset(PrimitiveType.Cylinder, $"{ModelFolder}/UIT_LampPost.asset", "UIT_LampPost");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Project404] Generated visible model assets under Assets/Project404/Art/Models.");
        }

        public static void GenerateModelAssetsBatchmode()
        {
            GenerateModelAssets();
            EditorApplication.Exit(0);
        }

        private static void CreatePrimitiveMeshAsset(PrimitiveType primitiveType, string assetPath, string meshName)
        {
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(assetPath);
            if (existing != null)
            {
                AssetDatabase.DeleteAsset(assetPath);
            }

            var temp = GameObject.CreatePrimitive(primitiveType);
            try
            {
                var sourceMesh = temp.GetComponent<MeshFilter>().sharedMesh;
                var mesh = Object.Instantiate(sourceMesh);
                mesh.name = meshName;
                AssetDatabase.CreateAsset(mesh, assetPath);
            }
            finally
            {
                Object.DestroyImmediate(temp);
            }
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var parent = System.IO.Path.GetDirectoryName(path)?.Replace("\\", "/");
            AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
        }
    }
}
