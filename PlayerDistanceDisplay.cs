using UnityEngine;
using TMPro;     

public class PlayerDistanceDisplay : MonoBehaviour
{
    public Camera playerCamera;       
    public TMP_Text distanceText;     

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float distance = Vector3.Distance(startPosition, transform.position);
        distanceText.text = $"Distance from starting position: {distance:F2}";
    }
}
