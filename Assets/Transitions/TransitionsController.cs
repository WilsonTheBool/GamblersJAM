using System.Collections;
using UnityEngine;

namespace Assets.Transitions
{
    public class TransitionsController : MonoBehaviour
    {

        public static TransitionsController Instance;

        public GameObject CurentText;

        private void Awake()
        {
            if(Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(this.gameObject);
            }
        }

       public static void AddNewText(GameObject go)
        {
            if (Instance != null)
            {
                if (Instance.CurentText != null)
                {
                    Destroy(Instance.CurentText.gameObject);
                }

                Instantiate(go, Instance.transform);
            }
        }

        public static void RemoveText(GameObject go)
        {
            if (Instance != null)
            {
                if (Instance.CurentText != null)
                {
                    Destroy(Instance.CurentText.gameObject);
                }

                Instantiate(go, Instance.transform);
            }
        }
    }
}