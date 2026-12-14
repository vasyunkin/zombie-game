using UnityEngine;
using UnityEngine.SceneManagement;

namespace ZombieGame
{
    public sealed class MainMenuActions : MonoBehaviour
    {
        private void Awake() => Time.timeScale = 1f;

        public void StartMatch()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Game");
        }

        public void Quit() => Application.Quit();
    }
}
