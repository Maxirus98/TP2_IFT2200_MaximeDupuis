using System;
using UnityEngine;

/// <summary>
/// Script on parent floor that rotates a segment of the floor
/// </summary>
public class StatueRotationHandler : MonoBehaviour
{

    /// <summary>
    /// Variables
    /// </summary>
    [SerializeField]
    private float[] possibleRotationAngles;

    [SerializeField]
    private float winRotation;
    [SerializeField]
    private int statueRotationIndex;
    [SerializeField]
    private AudioClip stoneSound;

    private int rotAngleIndex = 0;

    /// <summary>
    /// Dust particle system
    /// </summary>
    private ParticleSystem ps;

    private bool correctStatueRotation = false;

    private void Start()
    {
        ps = GetComponentInChildren<ParticleSystem>();
    }

    /// <summary>
    /// Set the index incrementation value according to where the currentIndex of the array and increment it by that amount
    /// </summary>
    public void RotateToNextAngle()
    {
        ps.Play();
        // TODO: Play stone moving on stone sound

        rotAngleIndex += 1;
        if (rotAngleIndex >= possibleRotationAngles.Length)
        {
            rotAngleIndex = 0;
        }

        correctStatueRotation = possibleRotationAngles[rotAngleIndex] == winRotation;

        // Play audio
        AudioEvents.OnPlayAudio.Invoke(stoneSound);

        // Check for win
        StatueEvents.OnRotate.Invoke(correctStatueRotation, statueRotationIndex);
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
}
