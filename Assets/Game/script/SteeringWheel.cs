using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;

public class SteeringWheel : XRBaseInteractable
{
    public Transform wheelTransform;
    public float rotationMultiplier = 1f;  // Adjust sensitivity

    private XRBaseInteractor interactor;
    private Renderer wheelRenderer;
    private Color originalColor = Color.white;
    public Color grabColor = Color.green;

    private Quaternion lastInteractorRotation;
    private float currentRotation = 0f;
    public ForkliftDrive forkliftDrive;

    private bool hasGrabbedSteering = false;
    private bool steeringoff = false;

    // Haptic feedback settings
    public float hapticStrength = 0.5f;
    public float hapticDuration = 0.2f;

    protected override void Awake()
    {
        base.Awake();
        wheelRenderer = GetComponentInChildren<Renderer>();
        if (wheelRenderer != null)
        {
            originalColor = wheelRenderer.material.color;
        }
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        interactor = args.interactorObject as XRBaseInteractor;

        if (interactor != null)
        {
            lastInteractorRotation = interactor.transform.rotation;
        }

        if (wheelRenderer != null)
        {
            wheelRenderer.material.color = grabColor;
        }

        if (!hasGrabbedSteering)
        {
            forkliftDrive.trainingSystem?.NextStep();
            hasGrabbedSteering = true;
            TriggerHapticFeedback();  // Trigger haptic feedback when grabbed
        }
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);
        interactor = null;

        if (wheelRenderer != null)
        {
            wheelRenderer.material.color = originalColor;
        }

        if (hasGrabbedSteering && !steeringoff)
        {
            forkliftDrive.trainingSystem?.NextStep();
            steeringoff = true;
            TriggerHapticFeedback();  // Trigger haptic feedback when released
        }
    }

    void Update()
    {
        if (interactor != null)
        {
            // Calculate the rotation delta
            Quaternion currentRotationQuat = interactor.transform.rotation;
            Quaternion deltaRotation = currentRotationQuat * Quaternion.Inverse(lastInteractorRotation);
            lastInteractorRotation = currentRotationQuat;

            // Convert delta to Euler angles and extract Y rotation
            float deltaYaw = deltaRotation.eulerAngles.y;
            if (deltaYaw > 180) deltaYaw -= 360; // Normalize to -180 to 180

            // Apply rotation to the wheel
            currentRotation += deltaYaw * rotationMultiplier;
            currentRotation = Mathf.Clamp(currentRotation, -540f, 540f); // Optional clamp

            // Rotate around Z axis to simulate steering
            wheelTransform.localRotation = Quaternion.Euler(0, 0, -currentRotation);

            // Link with forklift driving system
            if (forkliftDrive != null)
            {
                forkliftDrive.wheelTurnAngle = currentRotation;
            }
        }
    }

    // Trigger haptic feedback
    void TriggerHapticFeedback()
    {
        InputDevice leftDevice = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        InputDevice rightDevice = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

        if (leftDevice.isValid)
            leftDevice.SendHapticImpulse(0, hapticStrength, hapticDuration);

        if (rightDevice.isValid)
            rightDevice.SendHapticImpulse(0, hapticStrength, hapticDuration);
    }
}
