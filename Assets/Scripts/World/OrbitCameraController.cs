using UnityEngine;
using UnityEngine.InputSystem;

namespace TechnologyEmpire.World
{
    public sealed class OrbitCameraController : MonoBehaviour
    {
        public Transform Target;
        public float Distance = 28f;
        public float Yaw = 28f;
        public float Pitch = 26f;
        public float MinDistance = 10f;
        public float MaxDistance = 38f;
        public float MinPitch = 22f;
        public float MaxPitch = 68f;
        public Vector2 PanLimit = new Vector2(16f, 14f);

        private Vector3 focus = new Vector3(0f, 2.2f, -1f);
        private Vector3 focusVelocity;
        private float yawVelocity;
        private float pitchVelocity;
        private float distanceVelocity;
        private float targetYaw = 28f;
        private float targetPitch = 26f;
        private float targetDistance = 28f;
        private Vector3 targetFocus = new Vector3(0f, 2.2f, -1f);
        private Vector2 lastPointer;
        private bool dragging;
        private float lastPinch;
        private float lastTwist;
        private bool multiTouch;

        public void ResetView()
        {
            targetYaw = 28f;
            targetPitch = 26f;
            targetDistance = 28f;
            targetFocus = new Vector3(0f, 2.2f, -1f);
        }

        public void RotateBy(float degrees)
        {
            targetYaw += degrees;
        }

        public void ZoomBy(float amount)
        {
            targetDistance = Mathf.Clamp(targetDistance + amount, MinDistance, MaxDistance);
        }

        private void LateUpdate()
        {
            ReadMouse();
            ReadTouch();

            targetFocus.x = Mathf.Clamp(targetFocus.x, -PanLimit.x, PanLimit.x);
            targetFocus.z = Mathf.Clamp(targetFocus.z, -PanLimit.y, PanLimit.y);
            targetPitch = Mathf.Clamp(targetPitch, MinPitch, MaxPitch);
            targetDistance = Mathf.Clamp(targetDistance, MinDistance, MaxDistance);

            Yaw = Mathf.SmoothDampAngle(Yaw, targetYaw, ref yawVelocity, 0.12f);
            Pitch = Mathf.SmoothDamp(Pitch, targetPitch, ref pitchVelocity, 0.12f);
            Distance = Mathf.SmoothDamp(Distance, targetDistance, ref distanceVelocity, 0.12f);
            focus = Vector3.SmoothDamp(focus, targetFocus, ref focusVelocity, 0.12f);

            Quaternion rotation = Quaternion.Euler(Pitch, Yaw, 0f);
            transform.position = focus + rotation * new Vector3(0f, 0f, -Distance);
            transform.rotation = rotation;
        }

        private void ReadMouse()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null || Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            {
                return;
            }

            Vector2 position = mouse.position.ReadValue();
            if (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame)
            {
                dragging = true;
                lastPointer = position;
            }

            if (mouse.leftButton.wasReleasedThisFrame && mouse.rightButton.wasReleasedThisFrame)
            {
                dragging = false;
            }

            if (dragging && mouse.leftButton.isPressed)
            {
                Vector2 delta = position - lastPointer;
                targetFocus += Quaternion.Euler(0f, Yaw, 0f) * new Vector3(-delta.x, 0f, -delta.y) * 0.025f;
                lastPointer = position;
            }
            else if (dragging && mouse.rightButton.isPressed)
            {
                Vector2 delta = position - lastPointer;
                targetYaw += delta.x * 0.18f;
                targetPitch -= delta.y * 0.12f;
                lastPointer = position;
            }

            float scroll = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.01f)
            {
                targetDistance -= scroll * 0.01f;
            }
        }

        private void ReadTouch()
        {
            Touchscreen screen = Touchscreen.current;
            if (screen == null)
            {
                return;
            }

            int pressed = 0;
            Vector2 first = Vector2.zero;
            Vector2 second = Vector2.zero;
            foreach (var touch in screen.touches)
            {
                if (!touch.press.isPressed)
                {
                    continue;
                }

                if (pressed == 0)
                {
                    first = touch.position.ReadValue();
                }
                else if (pressed == 1)
                {
                    second = touch.position.ReadValue();
                }

                pressed++;
            }

            if (pressed == 1)
            {
                if (!dragging || multiTouch)
                {
                    lastPointer = first;
                }
                else
                {
                    Vector2 delta = first - lastPointer;
                    targetFocus += Quaternion.Euler(0f, Yaw, 0f) * new Vector3(-delta.x, 0f, -delta.y) * 0.02f;
                    lastPointer = first;
                }

                dragging = true;
                multiTouch = false;
            }
            else if (pressed >= 2)
            {
                float pinch = Vector2.Distance(first, second);
                float twist = Mathf.Atan2(second.y - first.y, second.x - first.x) * Mathf.Rad2Deg;
                if (!multiTouch)
                {
                    lastPinch = pinch;
                    lastTwist = twist;
                }
                else
                {
                    targetDistance -= (pinch - lastPinch) * 0.03f;
                    targetYaw += Mathf.DeltaAngle(lastTwist, twist);
                    lastPinch = pinch;
                    lastTwist = twist;
                }

                multiTouch = true;
                dragging = false;
            }
            else
            {
                dragging = false;
                multiTouch = false;
            }
        }
    }
}
