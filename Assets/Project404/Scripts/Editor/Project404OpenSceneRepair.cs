using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project404.Editor
{
    public static class Project404OpenSceneRepair
    {
        public static void RepairCampusExteriorOpenScene()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.name != "Campus_Exterior")
            {
                Debug.LogWarning($"[Project404] Repair skipped. Active scene is '{scene.name}', expected 'Campus_Exterior'.");
                return;
            }

            // Reset the round block roof pieces in case they were dragged in-editor.
            SetTransform("BlockA_Roof", new Vector3(2.2f, 4.05f, 0.4f), new Vector3(5.67f, 0.18f, 5.67f), Quaternion.identity);
            SetTransform("BlockA_Dome", new Vector3(2.2f, 4.65f, 0.4f), new Vector3(4.05f, 0.55f, 4.05f), Quaternion.identity);

            // Reset the service house roof and frontage, which is the most likely manual-drag casualty.
            SetTransform("ServiceHouse", new Vector3(-18.2f, 2.45f, -13f), new Vector3(6f, 2.2f, 4.8f), Quaternion.identity);
            SetTransform("ServiceHouseRoofL", new Vector3(-18.2f, 3.95f, -13.62f), new Vector3(6.3f, 0.14f, 2.6f), Quaternion.Euler(22f, 0f, 0f));
            SetTransform("ServiceHouseRoofR", new Vector3(-18.2f, 3.95f, -12.38f), new Vector3(6.3f, 0.14f, 2.6f), Quaternion.Euler(-22f, 0f, 0f));
            SetTransform("ServiceHouseDoor", new Vector3(-18.2f, 2.25f, -10.56f), new Vector3(1.1f, 1.8f, 0.08f), Quaternion.identity);
            SetTextObjectTransform("ServiceHouseSign", new Vector3(-18.2f, 3.2f, -10.5f), Quaternion.Euler(0f, 180f, 0f));

            // Move the student affairs office cluster away from the service house if it is still on the old layout.
            var office = FindTransformExact("DoanOffice");
            if (office != null && office.position.z < 0f)
            {
                MoveClusterStartingWith("DoanOffice", new Vector3(-0.6f, 0f, 5.7f));
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[Project404] Repaired open Campus_Exterior scene.");
        }

        private static void SetTransform(string objectName, Vector3 position, Vector3 scale, Quaternion rotation)
        {
            var transform = FindTransformExact(objectName);
            if (transform == null)
            {
                return;
            }

            transform.position = position;
            transform.localScale = scale;
            transform.rotation = rotation;
        }

        private static void SetTextObjectTransform(string objectName, Vector3 position, Quaternion rotation)
        {
            var transform = FindTransformExact(objectName);
            if (transform == null)
            {
                return;
            }

            transform.position = position;
            transform.rotation = rotation;
        }

        private static void MoveClusterStartingWith(string prefix, Vector3 delta)
        {
            foreach (var transform in Resources.FindObjectsOfTypeAll<Transform>()
                         .Where(t => t != null
                                     && t.gameObject.scene.IsValid()
                                     && t.name.StartsWith(prefix, StringComparison.Ordinal)))
            {
                transform.position += delta;
            }
        }

        private static Transform FindTransformExact(string objectName)
        {
            return Resources.FindObjectsOfTypeAll<Transform>()
                .FirstOrDefault(t => t != null
                                     && t.gameObject.scene.IsValid()
                                     && string.Equals(t.name, objectName, StringComparison.Ordinal));
        }
    }
}
