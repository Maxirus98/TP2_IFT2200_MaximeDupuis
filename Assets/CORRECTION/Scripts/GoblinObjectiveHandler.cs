using UnityEngine;

/// <summary>
/// Script on plant to trigger when the fire is near the player
/// </summary>
public class GoblinObjectiveHandler : MonoBehaviour
{
    [SerializeField]
    private Material successMaterial;
    [SerializeField]
    private GameObject lightBulb;
    [SerializeField]
    private GameObject portal;
    [SerializeField]
    private GameObject wall;
    private MeshRenderer meshRenderer;
    private bool plantAlive;
    [SerializeField]
    private AudioClip fireDropSound;

    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            PlayerController player;
            if (other.transform.parent.gameObject.TryGetComponent<PlayerController>(out player))
            {
                if(player.CurrentlyEquippedObject != null)
                {
                    meshRenderer.material = successMaterial;
                    lightBulb.SetActive(true);
                    portal.SetActive(true);
                    wall.SetActive(false);
                    player.CompleteObjective();
                    DialogueEvents.OnDialogueTriggerEnter.Invoke("Merci! Le portail s'ouvre.", Color.whiteSmoke);
                    plantAlive = true;
                    AudioEvents.OnPlayAudio.Invoke(fireDropSound);
                }
                else
                {
                        if(!plantAlive)
                    DialogueEvents.OnDialogueTriggerEnter.Invoke("Redonnez la flâmme à ma pauvre plante et le portail s'ouvrira.", Color.darkKhaki);
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            var clearTime = 2f;
            DialogueEvents.OnDialogueTriggerExit.Invoke(clearTime);
        }
    }
}
