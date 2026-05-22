using System;
using UnityEngine;

[System.Serializable]
public enum ButtonFlags
{
    Fall,
    RotateForward,
    RotateBackward,
    RotateX,
}

public class DeceivingWallRotatorHandler : MonoBehaviour
{
    public static Action OnButtonStepOver;

    [SerializeField]
    private Transform parentWallRotator;
    [SerializeField]
    private ButtonFlags ButtonFunctionality;
    private Vector3 rotationDirection = Vector3.zero;
    private float targetAngle = 0f;
    private bool rotating = false;
    [SerializeField]
    private AudioClip buttonPressSound;

    private void OnEnable()
    {
        OnButtonStepOver += DisableOtherRotators;
    }

    /// <summary>
    /// Disable ALL buttons rotation flag
    /// </summary>
    private void DisableOtherRotators()
    {
        rotating = false;
    }

    private void Update()
    {
        if (!rotating) return;
        // Check if the rotation in y is near the wanted angle
        Quaternion newRotation = Quaternion.AngleAxis(targetAngle, rotationDirection);
        parentWallRotator.rotation = Quaternion.Lerp(parentWallRotator.rotation, newRotation, Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            transform.GetChild(0).gameObject.SetActive(true);

            if (!ButtonFunctionality.Equals(ButtonFlags.Fall))
            {
                targetAngle = targetAngle <= 0f ? 90f : 0f;
                // Disable all deceiving (red) buttons rotation
                OnButtonStepOver.Invoke();
                // Then enable this deceiving button rotation only
                rotating = true;

                // PlaySound
                AudioEvents.OnPlayAudio.Invoke(buttonPressSound);
            }

            switch (ButtonFunctionality)
            {
                case ButtonFlags.Fall:
                    rotationDirection = Vector3.zero;
                    var rb = GetComponent<Rigidbody>();
                    rb.isKinematic = false;
                    rb.useGravity = true;
                    break;
                case ButtonFlags.RotateForward:
                    rotationDirection = Vector3.forward;
                    break;
                case ButtonFlags.RotateBackward:
                    rotationDirection = Vector3.back;
                    break;
                case ButtonFlags.RotateX:
                    rotationDirection = Vector3.right;      
                    break;
                default:
                    return;
            }
        }
    }

    private void OnDisable()
    {
        OnButtonStepOver -= DisableOtherRotators;
    }
}
