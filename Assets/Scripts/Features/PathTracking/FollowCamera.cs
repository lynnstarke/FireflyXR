using UnityEngine;

namespace PathTracking
{
    public class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Vector3 offset = new Vector3(0, -0.3f, 1.5f);
        [SerializeField] private float smoothSpeed = 5f;
        [SerializeField] private bool onlyFollowRotation = false;

        private void Start()
        {
            if (cameraTransform == null)
            {
                cameraTransform = Camera.main.transform;
            }
        }

        private void LateUpdate()
        {
            if (cameraTransform == null) return;

            if (onlyFollowRotation)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, cameraTransform.rotation, smoothSpeed * Time.deltaTime);
            }
            else
            {
                Vector3 targetPosition = cameraTransform.position + cameraTransform.TransformDirection(offset);
                transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
                transform.rotation = Quaternion.Slerp(transform.rotation, cameraTransform.rotation, smoothSpeed * Time.deltaTime);
            }
        }
    }
}
