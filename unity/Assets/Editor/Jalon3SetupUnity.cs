using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjetComparaison.Editor
{
    public static class Jalon3SetupUnity
    {
        [MenuItem("Projet/Jalon 3/Créer la scène additive")]
        public static void CreerSceneAdditive()
        {
            if (!System.IO.Directory.Exists("Assets/Scenes"))
                System.IO.Directory.CreateDirectory("Assets/Scenes");

            string scenePath = "Assets/Scenes/TerrainDetail.unity";
            if (System.IO.File.Exists(scenePath))
            {
                Debug.Log("[JALON 3] La scène additive existe déjà.");
                return;
            }

            Scene scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single
            );

            GameObject detail = new GameObject("Détails terrain");
            detail.transform.position = Vector3.zero;
            detail.AddComponent<Light>();

            Light light = detail.GetComponent<Light>();
            light.type = LightType.Point;
            light.range = 18f;
            light.intensity = 0.6f;

            EditorSceneManager.SaveScene(scene, scenePath);
            EditorSceneManager.OpenScene(
                "Assets/Scenes/SampleScene.unity",
                OpenSceneMode.Single
            );
            Debug.Log("[JALON 3] Scène additive créée : " + scenePath);
        }

        [MenuItem("Projet/Jalon 3/Configurer la scène Unity")]
        public static void Configurer()
        {
            Scene active = EditorSceneManager.OpenScene(
                "Assets/Scenes/SampleScene.unity",
                OpenSceneMode.Single
            );

            Camera camera = Object.FindAnyObjectByType<Camera>();
            if (camera != null)
            {
                if (camera.GetComponent<ProjetComparaison.CameraPathReplayer>() == null)
                    camera.gameObject.AddComponent<ProjetComparaison.CameraPathReplayer>();

                if (camera.GetComponent<ProjetComparaison.ZeroAllocationMonitor>() == null)
                    camera.gameObject.AddComponent<ProjetComparaison.ZeroAllocationMonitor>();

                if (camera.GetComponent<ProjetComparaison.UnityInteractionController>() == null)
                    camera.gameObject.AddComponent<ProjetComparaison.UnityInteractionController>();

                if (camera.GetComponent<ProjetComparaison.AdditiveSceneLoader>() == null)
                    camera.gameObject.AddComponent<ProjetComparaison.AdditiveSceneLoader>();
            }

            EditorSceneManager.SaveScene(active);
            Debug.Log("[JALON 3] Caméra, rejeu, allocation, interaction et loader additif configurés.");
        }

        [MenuItem("Projet/Jalon 3/Configurer les builds")]
        public static void ConfigurerBuilds()
        {
            EditorBuildSettingsScene[] scenes =
            {
                new EditorBuildSettingsScene(
                    "Assets/Scenes/SampleScene.unity",
                    true
                ),
                new EditorBuildSettingsScene(
                    "Assets/Scenes/TerrainDetail.unity",
                    true
                )
            };

            EditorBuildSettings.scenes = scenes;
            Debug.Log("[JALON 3] Scènes principales/additive ajoutées aux paramètres de build.");
        }
    }
}
