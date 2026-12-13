using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Transitions
{
    public class ChangeScene : MonoBehaviour
    {
        public string SceneName;
        public void LoadScene()
        {
            SceneManager.LoadScene(SceneName);
        }
    }
}