using UnityEngine;
using UnityEngine.InputSystem;

public class TapToSelect : MonoBehaviour
{
    [SerializeField] private LayerMask interactableLayer;

    void Update()
    {
        Vector3 inputPos = Vector3.zero;
        bool inputDetected = false;

        #if UNITY_EDITOR
        if (Mouse.current != null && 
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            inputPos = Mouse.current.position.ReadValue();
            inputDetected = true;
            Debug.Log("Clic détecté à : " + inputPos);
        }
        #endif

        if (!inputDetected) return;

        var ray = Camera.main.ScreenPointToRay(inputPos);
        Debug.Log("Ray origin : " + ray.origin + " direction : " + ray.direction);
        
        if (Physics.Raycast(ray, out var hit, 10f, interactableLayer))
        {
            Debug.Log("Touché : " + hit.collider.gameObject.name);
            hit.collider.GetComponent<ControlPoint>()?.OnTap();
        }
        else
        {
            Debug.Log("Rien touché");
        }
    }
}