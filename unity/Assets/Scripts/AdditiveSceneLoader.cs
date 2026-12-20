using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjetComparaison
{
    public sealed class AdditiveSceneLoader : MonoBehaviour
    {
        [SerializeField] private string nomScene = "TerrainDetail";
        [SerializeField] private bool chargerAuDemarrage;

        private void Start()
        {
            if (chargerAuDemarrage)
                Charger();
        }

        [ContextMenu("Charger la scène additive")]
        public void Charger()
        {
            Scene scene = SceneManager.GetSceneByName(nomScene);
            if (scene.isLoaded)
                return;

            SceneManager.LoadSceneAsync(nomScene, LoadSceneMode.Additive);
        }

        [ContextMenu("Décharger la scène additive")]
        public void Decharger()
        {
            Scene scene = SceneManager.GetSceneByName(nomScene);
            if (scene.isLoaded)
                SceneManager.UnloadSceneAsync(nomScene);
        }
    }
}
