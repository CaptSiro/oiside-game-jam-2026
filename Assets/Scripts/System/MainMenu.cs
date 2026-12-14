using GameAudio;
using ScriptableObjects;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace System
{
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private MusicTrackSO mainMenuTrack;

        private void Start()
        {
            if (MusicController.Instance != null && mainMenuTrack != null)
            {
                MusicController.Instance.PlayMenuMusic(mainMenuTrack);
            }
        }

        public void StartGame()
        {
            SceneManager.LoadScene("Game");
        }

        public void QuitGame()
        {
            Application.Quit();
        }
    }
}