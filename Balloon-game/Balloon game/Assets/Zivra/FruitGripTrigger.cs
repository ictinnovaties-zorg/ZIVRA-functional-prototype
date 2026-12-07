using UnityEngine;
using Oculus.Interaction;

public class FruitGripTrigger : MonoBehaviour
{
    private Grabbable grabbable;
    private bool wasGrabbed = false;

    public enum FruitType { Cherry, Watermelon, Banana }
    public FruitType fruitType;

    private Main mainScript;

    private void Awake()
    {
        grabbable = GetComponent<Grabbable>();
        mainScript = FindObjectOfType<Main>();
    }

    private void Update()
    {
        // Grab detection
        if (!wasGrabbed && grabbable.SelectingPointsCount > 0)
        {
            wasGrabbed = true;
            OnGrab();
        }
        // Release detection
        else if (wasGrabbed && grabbable.SelectingPointsCount == 0)
        {
            wasGrabbed = false;
        }
    }

    private void OnGrab()
    {
        Debug.Log($"Fruit grabbed : {fruitType} ({gameObject.name})");

        switch (fruitType)
        {
            case FruitType.Cherry:
                mainScript?.RegisterPinchGrip();
                break;
            case FruitType.Watermelon:
                mainScript?.RegisterBigGrip();
                break;
            case FruitType.Banana:
                mainScript?.RegisterFistGrip();
                break;
        }
    }
}
