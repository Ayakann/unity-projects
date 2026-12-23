
using UnityEngine;
using Vuforia;

public class CarTrackingVisibility : MonoBehaviour
{
    public GameObject car;

    private ObserverBehaviour observer;

    void Awake()
    {
        observer = GetComponent<ObserverBehaviour>();
    }

    void OnEnable()
    {
        if (observer != null)
        {
            observer.OnTargetStatusChanged += OnStatusChanged;
        }
    }

    void Start()
    {
        if (observer != null)
        {
            UpdateVisibility(observer.TargetStatus);
        }
    }

    void OnDisable()
    {
        if (observer != null)
        {
            observer.OnTargetStatusChanged -= OnStatusChanged;
        }
    }

    private void OnStatusChanged(
        ObserverBehaviour behaviour,
        TargetStatus status)
    {
        UpdateVisibility(status);
    }

    private void UpdateVisibility(TargetStatus status)
    {
        bool tracked =
            status.Status == Status.TRACKED ||
            status.Status == Status.EXTENDED_TRACKED;

        if (car != null)
        {
            car.SetActive(tracked);
        }
    }
}
