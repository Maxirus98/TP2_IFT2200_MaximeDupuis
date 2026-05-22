using UnityEngine;

public class DialogueTriggerHandler : MonoBehaviour
{
    [SerializeField]
    private bool triggerOnce;

    [TextArea(5, 10)]
    [SerializeField]
    private string message;

    [SerializeField]
    private Color color = Color.white;

    [SerializeField]
    private float clearTime = 2f;

    private bool triggered;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            if (triggered) return;
            DialogueEvents.OnDialogueTriggerEnter.Invoke(message, color);
            triggered = triggerOnce;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            DialogueEvents.OnDialogueTriggerExit.Invoke(clearTime);
        }
    }
}
