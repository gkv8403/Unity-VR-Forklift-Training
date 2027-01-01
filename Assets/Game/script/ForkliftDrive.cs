using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections;

public class ForkliftDrive : MonoBehaviour
{
    [Header("Forklift Components")]
    public Transform forkliftBody;
    public Transform leftFrontWheel;
    public Transform rightFrontWheel;

    [Header("Pedals")]
    public Transform forwardPedal;
    public Transform backwardPedal;

    [Header("Settings")]
    public float moveSpeed = 2f;
    public float turnSpeed = 25f;

    [Header("Lift System")]
    public Transform liftObject;
    public Transform liftUpPedal;
    public Transform liftDownPedal;
    public float liftSpeed = 1f;
    public float maxHeight = 5.5f;
    public float minHeight = 0f;

    [Header("Ignition System")]
    public Transform ignitionSwitchCube;

    [Header("Training UI")]
    public SimpleForkliftTraining trainingSystem;

    [HideInInspector] public float wheelTurnAngle = 0f;

    private XRBaseInteractable liftUpInteractable, liftDownInteractable;
    private XRBaseInteractable forwardInteractable, backwardInteractable;
    private XRBaseInteractable ignitionInteractable;

    private Renderer liftUpRenderer, liftDownRenderer;
    private Renderer forwardPedalRenderer, backwardPedalRenderer;
    private Renderer ignitionRenderer;

    private Color liftUpOriginalColor, liftDownOriginalColor;
    private Color forwardOriginalColor, backwardOriginalColor;
    private Color ignitionOriginalColor;

    private bool isLiftingUp = false;
    private bool isLiftingDown = false;
    private bool isMovingForward = false;
    private bool isMovingBackward = false;
    private bool isIgnited = false;

    // Step tracking
    private bool ignitionStepDone = false;
    private bool moveForwardStepDone = false;
    private bool moveBackwardStepDone = false;
    private bool moveBackwardStepDone2 = false;
    private bool liftUpStepDone = false;
    private bool liftDownStepDone = false;
    private bool liftDownStepDone2 = false;

    // Haptic feedback strength
    public float hapticStrength = 0.5f;
    public float hapticDuration = 0.2f;

    // Camera shake settings
    public float shakeIntensity = 0.1f;
    public float shakeDuration = 0.2f;
    private Vector3 originalCameraPosition;

    private void Start()
    {
        // Save the original camera position for shake
        originalCameraPosition = Camera.main.transform.position;

        // Setup interactables
        forwardInteractable = forwardPedal.GetComponent<XRBaseInteractable>();
        backwardInteractable = backwardPedal.GetComponent<XRBaseInteractable>();
        liftUpInteractable = liftUpPedal.GetComponent<XRBaseInteractable>();
        liftDownInteractable = liftDownPedal.GetComponent<XRBaseInteractable>();
        ignitionInteractable = ignitionSwitchCube.GetComponent<XRBaseInteractable>();

        // Setup renderers and colors
        forwardPedalRenderer = forwardPedal.GetComponent<Renderer>();
        backwardPedalRenderer = backwardPedal.GetComponent<Renderer>();
        liftUpRenderer = liftUpPedal.GetComponent<Renderer>();
        liftDownRenderer = liftDownPedal.GetComponent<Renderer>();
        ignitionRenderer = ignitionSwitchCube.GetComponent<Renderer>();

        forwardOriginalColor = forwardPedalRenderer.material.color;
        backwardOriginalColor = backwardPedalRenderer.material.color;
        liftUpOriginalColor = liftUpRenderer.material.color;
        liftDownOriginalColor = liftDownRenderer.material.color;
        ignitionOriginalColor = ignitionRenderer.material.color;

        // Ignition
        ignitionInteractable.selectEntered.AddListener(_ =>
        {
            isIgnited = !isIgnited;
            ignitionRenderer.material.color = isIgnited ? Color.blue : Color.red;

            if (!ignitionStepDone && isIgnited)
            {
                trainingSystem?.NextStep();
                ignitionStepDone = true;
                TriggerHapticFeedback();  // Trigger haptic feedback
            }
        });

        // Forward
        forwardInteractable.selectEntered.AddListener(_ =>
        {
            isMovingForward = true;
            forwardPedalRenderer.material.color = Color.white;

            if (!moveForwardStepDone)
            {
                trainingSystem?.NextStep();
                moveForwardStepDone = true;
                TriggerHapticFeedback();  // Trigger haptic feedback
                StartCoroutine(CameraShake());  // Trigger camera shake
            }
        });

        forwardInteractable.selectExited.AddListener(_ =>
        {
            isMovingForward = false;
            forwardPedalRenderer.material.color = forwardOriginalColor;
        });

        // Backward
        backwardInteractable.selectEntered.AddListener(_ =>
        {
            isMovingBackward = true;
            backwardPedalRenderer.material.color = Color.white;

            if (!moveBackwardStepDone)
            {
                trainingSystem?.NextStep();
                moveBackwardStepDone = true;
                TriggerHapticFeedback();  // Trigger haptic feedback
                StartCoroutine(CameraShake());  // Trigger camera shake
            }
        });

        backwardInteractable.selectExited.AddListener(_ =>
        {
            isMovingBackward = false;
            backwardPedalRenderer.material.color = backwardOriginalColor;
            if (!moveBackwardStepDone2)
            {
                trainingSystem?.NextStep();
                moveBackwardStepDone2 = true;
            }
        });

        // Lift Up
        liftUpInteractable.selectEntered.AddListener(_ =>
        {
            isLiftingUp = true;
            liftUpRenderer.material.color = Color.white;

            if (!liftUpStepDone)
            {
                trainingSystem?.NextStep();
                liftUpStepDone = true;
                TriggerHapticFeedback();  // Trigger haptic feedback
            }
        });

        liftUpInteractable.selectExited.AddListener(_ =>
        {
            isLiftingUp = false;
            liftUpRenderer.material.color = liftUpOriginalColor;
        });

        // Lift Down
        liftDownInteractable.selectEntered.AddListener(_ =>
        {
            isLiftingDown = true;
            liftDownRenderer.material.color = Color.white;

            if (!liftDownStepDone)
            {
                trainingSystem?.NextStep();
                liftDownStepDone = true;
                TriggerHapticFeedback();  // Trigger haptic feedback
            }
        });

        liftDownInteractable.selectExited.AddListener(_ =>
        {
            isLiftingDown = false;
            liftDownRenderer.material.color = liftDownOriginalColor;
            if (!liftDownStepDone2)
            {
                trainingSystem?.NextStep();
                liftDownStepDone2 = true;
            }
        });
    }

    // Update the forklift movement and interactions
    void Update()
    {
        float steerNormalized = Mathf.Clamp(wheelTurnAngle / 540f, -1f, 1f);
        float steerVisualAngle = steerNormalized * 30f;

        if (leftFrontWheel) leftFrontWheel.localRotation = Quaternion.Euler(0, steerVisualAngle, 0);
        if (rightFrontWheel) rightFrontWheel.localRotation = Quaternion.Euler(0, steerVisualAngle, 0);

        if (!isIgnited) return;

        // Move forward
        if (isMovingForward)
        {
            forkliftBody.position += forkliftBody.forward * moveSpeed * Time.deltaTime;
            forkliftBody.Rotate(Vector3.up, steerNormalized * turnSpeed * Time.deltaTime);
        }

        // Move backward
        if (isMovingBackward)
        {
            forkliftBody.position -= forkliftBody.forward * moveSpeed * Time.deltaTime;
            forkliftBody.Rotate(Vector3.up, -steerNormalized * turnSpeed * Time.deltaTime);
        }

        // Lift system
        if (liftObject != null)
        {
            Vector3 liftPos = liftObject.localPosition;

            if (isLiftingUp) liftPos.y += liftSpeed * Time.deltaTime;
            if (isLiftingDown) liftPos.y -= liftSpeed * Time.deltaTime;

            liftPos.y = Mathf.Clamp(liftPos.y, minHeight, maxHeight);
            liftObject.localPosition = liftPos;
        }
    }

    // Trigger haptic feedback
    void TriggerHapticFeedback()
    {
        if (InputDevices.GetDeviceAtXRNode(XRNode.LeftHand).TryGetFeatureValue(CommonUsages.trigger, out float leftTrigger))
        {
            InputDevices.GetDeviceAtXRNode(XRNode.LeftHand).SendHapticImpulse(0, hapticStrength, hapticDuration);
        }

        if (InputDevices.GetDeviceAtXRNode(XRNode.RightHand).TryGetFeatureValue(CommonUsages.trigger, out float rightTrigger))
        {
            InputDevices.GetDeviceAtXRNode(XRNode.RightHand).SendHapticImpulse(0, hapticStrength, hapticDuration);
        }
    }

    // Coroutine for camera shake
    IEnumerator CameraShake()
    {
        Vector3 originalPosition = Camera.main.transform.position;
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            float xShake = Random.Range(-shakeIntensity, shakeIntensity);
            float yShake = Random.Range(-shakeIntensity, shakeIntensity);
            Camera.main.transform.position = originalPosition + new Vector3(xShake, yShake, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        Camera.main.transform.position = originalPosition;
    }
}
