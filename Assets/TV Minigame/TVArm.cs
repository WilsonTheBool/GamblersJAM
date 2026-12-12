using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.TV_Minigame
{
    public class TVArm : MonoBehaviour
    {
        public Camera camera;
        void Update()
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                var ray = camera.ScreenPointToRay(Mouse.current.position.ReadValue());
                var hit = Physics2D.Raycast(ray.origin, ray.direction);

                if(hit.collider != null)
                {
                    if(hit.collider.gameObject.TryGetComponent<TVButton>(out var button))
                    {
                        button.OnPress();
                    }
                }
            }

            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                var ray = camera.ScreenPointToRay(Mouse.current.position.ReadValue());
                var hit = Physics2D.Raycast(ray.origin, ray.direction);

                if (hit.collider != null)
                {
                    if (hit.collider.gameObject.TryGetComponent<TVButton>(out var button))
                    {
                        button.OnRelease();
                    }
                }
            }
        }
    }
}