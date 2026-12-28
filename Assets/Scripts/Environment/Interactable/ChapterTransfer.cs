using System.Collections;
using Player;
using Player.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Environment.Interactable
{
    public class ChapterTransfer : MonoBehaviour
    {
        [SerializeField] private string sceneToLoad;
        [SerializeField] private string screenText;

        
        private UIController uiController;
        public void Interact(PlayerMainScript playerRef)
        {
            Debug.Log("dont destroy " + playerRef.gameObject.name);
            uiController = playerRef.GetScript<UIController>();
            DontDestroyOnLoad(playerRef.gameObject);
            uiController.ShowTitleScreen(screenText);
            StartCoroutine(SceneTransferDelay(playerRef));
        }

        private IEnumerator SceneTransferDelay(PlayerMainScript playerRef)
        {
            yield return new WaitForSeconds(3f);
            if (name == "MainMenu")
            {
                Destroy(playerRef.gameObject);
            }
            SceneManager.LoadScene(sceneToLoad);
            uiController.HideTitleScreen();
        }
    }
}
