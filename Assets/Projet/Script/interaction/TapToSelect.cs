using UnityEngine;

public class TapToSelect : MonoBehaviour
{
    [SerializeField] private LayerMask interactableLayer;

    void Update()
    {
        Vector3 inputPos = Vector3.zero;
        bool inputDetected = false;

        #if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            inputPos = Input.mousePosition;
            inputDetected = true;
        }
        #else
        if (Input.touchCount > 0)
        {
            var touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                inputPos = touch.position;
                inputDetected = true;
            }
        }
        #endif

        if (!inputDetected) return;

        var ray = Camera.main.ScreenPointToRay(inputPos);
        if (Physics.Raycast(ray, out var hit, 10f, interactableLayer))
        {
            hit.collider.GetComponent<ControlPoint>()?.OnTap();
        }
    }
}