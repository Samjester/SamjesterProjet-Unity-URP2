using UnityEngine;
using TMPro;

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
            infoPanel.SetActive(true);
        isHolding = true;
    }

    void Update()
    {
        if (!isHolding || isValidated) return;

        if (Input.touchCount > 0 &&
            Input.GetTouch(0).phase == TouchPhase.Stationary)
        {
            holdTime += Time.deltaTime;
            if (holdTime >= HOLD_DURATION)
                Validate();
        }
        else
        {
            holdTime = 0f;
        }
    }

    void Validate()
    {
        isValidated = true;
        isHolding = false;
        GetComponent<Renderer>().material.color = Color.green;
        ScoreManager.Instance.AddPoint();
    }
}