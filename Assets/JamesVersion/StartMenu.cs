using System.Collections;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace JamesMLAgents
{
    public class StartMenu : MonoBehaviour
    {
        public string startSceneName;
        public AudioSource startMusic;

        public AudioSource buttonClick;

        void Start()
        {
            startMusic.Play();
        }

        public void StartGame()
        {
            buttonClick.Play();
            StartCoroutine(StartSceneLoad());
        }

        private IEnumerator StartSceneLoad()
        {
            yield return new WaitForSeconds(0.5f);
            SceneManager.LoadScene(startSceneName);
            startMusic.Stop();
        }

        public void QuitGame()
        {
            buttonClick.Play();
            Debug.Log("StartMenu: Game Ended");
            Application.Quit();
        }

        public void GoToStartMenu()
        {
            SceneManager.LoadScene("StartMenu");
        }
    }
}