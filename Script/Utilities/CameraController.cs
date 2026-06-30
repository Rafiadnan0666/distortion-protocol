using UnityEngine;

namespace DistortionProtocol
{
    public class CameraController : MonoBehaviour
    {
        public static CameraController Instance { get; private set; }

        [SerializeField] private Transform target;
        [SerializeField] private float smoothSpeed = 5f;
        [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);

        private Vector3 targetPosition;
        private bool isLookingAtTarget;
        private Vector3 lookAtPosition;
        private float lookAtDuration;
        private float lookAtTimer;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            if (target == null)
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p != null) target = p.transform;
            }
        }

        private void LateUpdate()
        {
            if (isLookingAtTarget)
            {
                lookAtTimer += Time.deltaTime;
                float t = lookAtTimer / lookAtDuration;
                transform.position = Vector3.Lerp(transform.position, lookAtPosition + offset, t);

                if (t >= 1f)
                {
                    isLookingAtTarget = false;
                }
                return;
            }

            if (target == null) return;
            targetPosition = target.position + offset;
            transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
        }

        public void LookAt(Vector3 position, float duration)
        {
            lookAtPosition = position;
            lookAtDuration = duration;
            lookAtTimer = 0f;
            isLookingAtTarget = true;
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        public void SetSmoothSpeed(float speed)
        {
            smoothSpeed = speed;
        }
    }
}
