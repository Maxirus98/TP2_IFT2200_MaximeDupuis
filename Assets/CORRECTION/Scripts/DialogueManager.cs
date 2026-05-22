using System;
using System.Collections;
using TMPro;
using UnityEngine;

public static class DialogueEvents
{
    public static Action<string, Color> OnDialogueTriggerEnter;
    public static Action<float> OnDialogueTriggerExit;
}

public class DialogueManager : MonoBehaviour
{
    private string currentMessage = "";

    [SerializeField]
    private TextMeshProUGUI textUi;

    private void OnEnable()
    {
        DialogueEvents.OnDialogueTriggerEnter += SetMessage;
        DialogueEvents.OnDialogueTriggerExit += ClearMessage;
    }

    public void SetMessage(string message, Color color) {
        if (currentMessage.Equals(message)) return;

        // Stop Coroutine to not erase the CURRENT message
        StopAllCoroutines();

        // Set Ui Message
        currentMessage = message;
        textUi.color = color;
        textUi.text = message;
    }

    public void ClearMessage(float clearTime)
    {
        StartCoroutine(nameof(ClearMessageCoroutine), clearTime);
    }

    private IEnumerator ClearMessageCoroutine(float clearTime)
    {
        yield return new WaitForSeconds(clearTime);
        currentMessage = "";
        textUi.text = "";
    }


    private void OnDisable()
    {
        DialogueEvents.OnDialogueTriggerEnter -= SetMessage;
        DialogueEvents.OnDialogueTriggerExit -= ClearMessage;


    }
}
