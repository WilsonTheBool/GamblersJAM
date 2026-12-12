using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.ClockScene
{
    public class HandFollowMouse : MonoBehaviour
    {
        public static HandFollowMouse Instance;

        public SpriteRenderer SpriteRenderer;

        public Camera camera;

        private void OnEnable()
        {
            Instance = this;   
        }

        private void OnDisable()
        {
            if(Instance == this) Instance = null;
        }

        private void Update()
        {
            var mouse = Mouse.current.position.ReadValue();

            Vector3 world = camera.ScreenToWorldPoint(mouse);
            
            transform.position = new Vector3(world.x, world.y, 0);
        }

        public static void HideHand()
        {
            if (Instance != null)
                Instance.SpriteRenderer.gameObject.SetActive(false);
        }

        public static void ShowHand()
        {
            if(Instance != null)
            Instance.SpriteRenderer.gameObject.SetActive(true);
        }
    }
}