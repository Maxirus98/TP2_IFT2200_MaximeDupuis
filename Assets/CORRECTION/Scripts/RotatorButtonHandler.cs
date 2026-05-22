using UnityEngine;

public class RotatorButtonHandler : MonoBehaviour
{
    [SerializeField]
    private PlatformRotationHandler handler;
    [SerializeField]
    private AudioClip buttonPressSound;

    public void OnButtonPress()
    {
        handler.RotateToNextAngle();

        //Show green button
        transform.GetChild(0).gameObject.SetActive(true);

        // PlaySound
        AudioEvents.OnPlayAudio.Invoke(buttonPressSound);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            OnButtonPress();
        }
    }
}
