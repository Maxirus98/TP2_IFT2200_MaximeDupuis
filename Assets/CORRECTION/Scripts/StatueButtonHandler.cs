using UnityEngine;

public class StatueButtonHandler : MonoBehaviour
{
    [SerializeField]
    StatueRotationHandler rotationHandler;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            rotationHandler.RotateToNextAngle();
        }
    }
}
