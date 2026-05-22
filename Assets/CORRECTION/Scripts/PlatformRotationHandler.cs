using UnityEngine;

/// <summary>
/// Script on parent floor that rotates a segment of the floor
/// </summary>
public class PlatformRotationHandler : MonoBehaviour
{
    /// <summary>
    /// Constant
    /// </summary>
    private const int INCREMENT = 1;
    private const int DECREMENT = -1;

    /// <summary>
    /// Variables
    /// </summary>
    [Tooltip("Arrow sprite gameObject to orient the players")]
    [SerializeField]
    private GameObject arrow;

    private float[] possibleRotationAngles = {90f, 180f, 270f};
    private int rotAngleIndex = 0;
    private int rotAngleIncrementValue = 1;

    /// <summary>
    /// Set the index incrementation value according to where the currentIndex of the array and increment it by that amount
    /// </summary>
    public void RotateToNextAngle()
    {
        // Change the incrementation of the index according to the angle array
        if (rotAngleIndex <= 0)
        {
            rotAngleIncrementValue = INCREMENT;
        }
        else if (rotAngleIndex >= possibleRotationAngles.Length - 1)
        {
            rotAngleIncrementValue = DECREMENT;
        }

        rotAngleIndex += rotAngleIncrementValue;
    }

    private void Update()
    {
        // Check if the rotation in y is near the wanted angle
        if (Mathf.Abs(possibleRotationAngles[rotAngleIndex] - transform.eulerAngles.y) <= 1f)
        {
            var rot = transform.eulerAngles;
            rot.y = possibleRotationAngles[rotAngleIndex];
            transform.rotation = Quaternion.Euler(rot);
            return;
        }

        Quaternion newRotation = Quaternion.AngleAxis(possibleRotationAngles[rotAngleIndex], Vector3.up);
        transform.rotation = Quaternion.Lerp(transform.rotation, newRotation, Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ShowArrow();
        }
    }

    /// <summary>
    /// Show the children arrow sprite on top of this gameObject.
    /// </summary>
    private void ShowArrow()
    {
        arrow.SetActive(true);
    }
}
