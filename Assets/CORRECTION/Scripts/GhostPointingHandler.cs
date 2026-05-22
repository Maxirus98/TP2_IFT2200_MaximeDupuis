using System;
using System.Linq;
using UnityEngine;

public static class StatueEvents
{
    public static Action<bool, int> OnRotate;
}

public class GhostPointingHandler : MonoBehaviour
{
    private const float ROTATING_SPEED = 2.5f;
    [Tooltip("The sequence to point the statues")]
    [SerializeField]
    private Transform[] statuesSequence;
    private Animator animator;
    private float pointingTimestamp;
    private int currentStatueIndex = 0;
    private bool canPoint = false;

    private bool[] statueRotations = { false, false, false };

    [SerializeField]
    private ParticleSystem fireworkPS;

    private void OnEnable()
    {
        StatueEvents.OnRotate += CheckForWin;
    }

    private void CheckForWin(bool correctRotation, int statueRotationIndex)
    {
        statueRotations[statueRotationIndex] = correctRotation;
        // Linq guard clause if all statues have the correct rotation for the puzzle
        if (!statueRotations.All(r => r == true)) return;

        // Go up in smoke
        fireworkPS.gameObject.SetActive(true);

        // Disable the ghost
        gameObject.SetActive(false);
    }

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (!canPoint) return;

        Vector3 targetDir = statuesSequence[currentStatueIndex].position - transform.position;
        targetDir.y = 0;

        Vector3 newDir = Vector3.RotateTowards(transform.forward, targetDir, ROTATING_SPEED * Time.deltaTime, 0f);
        Debug.DrawRay(transform.position, newDir, Color.yellowNice);

        transform.rotation = Quaternion.LookRotation(newDir);

        if (Time.time >= pointingTimestamp)
        {
            animator.SetTrigger("Point");
            
            // Get current animation clip
            var animatorDefaultLayerClips = animator.GetCurrentAnimatorClipInfo(0);
            // Set the pointing animation clip length to be the cooldown of the pointing
            pointingTimestamp = Time.time + animatorDefaultLayerClips[0].clip.length;

            // Increment index or go back to 0
            currentStatueIndex = currentStatueIndex >= statuesSequence.Length - 1 ? 0 : currentStatueIndex + 1;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            canPoint = true;
        }
    }

    private void OnDisable()
    {
        StatueEvents.OnRotate -= CheckForWin;
    }
}
