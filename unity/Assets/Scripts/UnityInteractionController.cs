using UnityEngine;

namespace ProjetComparaison
{
    public sealed class UnityInteractionController : MonoBehaviour
    {
        [SerializeField] private Camera targetCamera;
        [SerializeField] private float rayDistance = 20f;
        [SerializeField] private LayerMask interactionMask = ~0;
        [SerializeField] private float deplacementForce = 1.5f;

        private Transform selected;
        private Vector3 holdOffset;

        private void Awake()
        {
            if (targetCamera == null)
                targetCamera = Camera.main;
        }

        private void Update()
        {
            bool pressSelection =
                Input.GetMouseButtonDown(0) ||
                (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began);

            bool pressRelease =
                Input.GetMouseButtonUp(0) ||
                (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended);

            if (pressSelection)
                SelectUnderPointer();

            if (selected != null && pressRelease)
                selected = null;

            if (selected != null)
                selected.position = GetPointerRay().GetPoint(rayDistance * 0.35f) + holdOffset;
        }

        private void SelectUnderPointer()
        {
            Ray ray = GetPointerRay();
            if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, interactionMask))
            {
                if (hit.rigidbody != null)
                    hit.rigidbody.AddForce(ray.direction * deplacementForce, ForceMode.VelocityChange);

                selected = hit.transform;
                holdOffset = selected.position - hit.point;
            }
        }

        private Ray GetPointerRay()
        {
            Vector3 pointer = Input.mousePosition;
            if (Input.touchCount > 0)
                pointer = Input.GetTouch(0).position;

            return targetCamera.ScreenPointToRay(pointer);
        }
    }
}
