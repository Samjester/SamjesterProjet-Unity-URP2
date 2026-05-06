using UnityEngine;

public class TapToSelect : MonoBehaviour
{
    [SerializeField] private LayerMask interactableLayer;

    void Update()
    {
        if (Input.touchCount == 0) return;
        
        var touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Began) return;

        var ray = Camera.main.ScreenPointToRay(touch.position);
        if (Physics.Raycast(ray, out var hit, 10f, interactableLayer))
        {
            hit.collider.GetComponent<ControlPoint>()?.OnTap();
        }
    }
}