
using UnityEngine;
using Vuforia;

public class CarVisibility : MonoBehaviour
{
    public GameObject car;
    public ObserverBehaviour imageTargetObserver;

    private bool isTracked = false;
    private bool userWantsVisible = true;

    void OnEnable()
    {
        if (imageTargetObserver != null)
        {
            imageTargetObserver.OnTargetStatusChanged += OnTargetStatusChanged;

            UpdateTrackingStatus(imageTargetObserver.TargetStatus);
        }
    }

    void OnDisable()
    {
        if (imageTargetObserver != null)
        {
            imageTargetObserver.OnTargetStatusChanged -= OnTargetStatusChanged;
        }
    }

    private void OnTargetStatusChanged(
        ObserverBehaviour observer,
        TargetStatus targetStatus)
    {
        UpdateTrackingStatus(targetStatus);
    }

    private void UpdateTrackingStatus(TargetStatus targetStatus)
    {
        isTracked =
            targetStatus.Status == Status.TRACKED ||
            targetStatus.Status == Status.EXTENDED_TRACKED;

        UpdateCarVisibility();
    }

    private void UpdateCarVisibility()
    {
        if (car != null)
        {
            car.SetActive(userWantsVisible && isTracked);
        }
    }

    public void ShowCar()
    {
        userWantsVisible = true;
        UpdateCarVisibility();
    }

    public void HideCar()
    {
        userWantsVisible = false;
        UpdateCarVisibility();
    }
}
