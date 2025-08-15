using UnityEngine;
using UnityEngine.SceneManagement;
using CodeBase.CompositionRoot;

namespace CodeBase.Infrastructure
{
    public class GameRunner : MonoBehaviour
    {
        private const string BOOTSTRAP_SCENE = "BoostrapScene";
        
        private void Awake()
        {
            var bootstrapper = FindObjectOfType<GameBootstrapper>();
            
            if (bootstrapper != null) 
                return;

            var lifetimeScope = FindObjectOfType<GameLifetimeScope>();
            
            if (lifetimeScope != null)
                return;

            if (SceneManager.GetActiveScene().name != BOOTSTRAP_SCENE)
            {
                Debug.Log($"Current scene: {SceneManager.GetActiveScene().name}. Loading bootstrap scene: {BOOTSTRAP_SCENE}");
                SceneManager.LoadScene(BOOTSTRAP_SCENE);
                return;
            }
        }
    }
}