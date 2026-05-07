using UnityEngine;
using UnityEngine.InputSystem;

public class ControlPoint : MonoBehaviour
{
    [SerializeField] private string pointName = "Filtre à huile";
    [SerializeField] private GameObject infoPanel;

    private bool isValidated = false;
    private float holdTime = 0f;
    private bool isHolding = false;
    private const float HOLD_DURATION = 2f;

    public void OnTap()
    {
        if (infoPanel != null)
        {
            infoPanel.SetActive(true);
            Debug.Log("InfoPanel activé sur : " + pointName);
        }
        else
        {
            Debug.Log("InfoPanel est NULL sur : " + pointName);
        }
        isHolding = true;
    }

    void Update()
    {
        if (!isHolding || isValidated) return;

        #if UNITY_EDITOR
        if (Mouse.current != null && 
            Mouse.current.leftButton.isPressed)
        {
            holdTime += Time.deltaTime;
            if (holdTime >= HOLD_DURATION)
                Validate();
        }
        else
        {
            holdTime = 0f;
        }
        #else
        if (Touchscreen.current != null && 
            Touchscreen.current.primaryTouch.press.isPressed)
        {
            holdTime += Time.deltaTime;
            if (holdTime >= HOLD_DURATION)
                Validate();
        }
        else
        {
            holdTime = 0f;
        }
        #endif
    }

    void Validate()
    {
        isValidated = true;
        isHolding = false;
        GetComponent<Renderer>().material.color = Color.green;
        ScoreManager.Instance.AddPoint();
        Debug.Log(pointName + " validé !");
    }
}