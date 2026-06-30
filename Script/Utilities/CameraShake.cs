using UnityEngine;

namespace DistortionProtocol
{
    public class CameraShake : MonoBehaviour
    {
        public static CameraShake Instance { get; private set; }

        private Vector3 originalPos;
        private float shakeIntensity;
        private float shakeDuration;
        private float shakeTimer;
        private bool isShaking;
        private ShakePattern currentPattern;

        public enum ShakePattern { Normal, Directional, Explosive, Vibrate }

        private void Awake()
        {
            Instance = this;
        }

        private void LateUpdate()
        {
            if (!isShaking) return;

            shakeTimer += Time.deltaTime;
            float t = shakeTimer / shakeDuration;

            if (t >= 1f)
            {
                isShaking = false;
                transform.localPosition = originalPos;
                return;
            }

            float intensity = Mathf.Lerp(shakeIntensity, 0f, t);
            Vector3 offset;

            switch (currentPattern)
            {
                case ShakePattern.Directional:
                    float angle = (float)(t * System.Math.PI * 4);
                    offset = new Vector3(
                        Mathf.Sin(angle) * intensity,
                        Mathf.Cos(angle * 0.7f) * intensity * 0.5f,
                        0f
                    );
                    break;

                case ShakePattern.Explosive:
                    float decay = Mathf.Exp(-t * 3f);
                    offset = Random.insideUnitSphere * intensity * decay;
                    offset.z = 0f;
                    break;

                case ShakePattern.Vibrate:
                    offset = new Vector3(
                        (Random.value > 0.5f ? 1 : -1) * intensity * 0.7f,
                        (Random.value > 0.5f ? 1 : -1) * intensity * 0.3f,
                        0f
                    );
                    break;

                default:
                    offset = Random.insideUnitSphere * intensity;
                    offset.z = 0f;
                    break;
            }

            transform.localPosition = originalPos + offset;
        }

        public void Shake(float duration, float intensity, ShakePattern pattern = ShakePattern.Normal)
        {
            originalPos = transform.localPosition;
            shakeDuration = duration;
            shakeIntensity = intensity;
            shakeTimer = 0f;
            isShaking = true;
            currentPattern = pattern;
        }

        public void StopShake()
        {
            isShaking = false;
            transform.localPosition = originalPos;
        }
    }
}
