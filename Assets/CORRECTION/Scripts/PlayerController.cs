using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    /// <summary>
    /// Constants
    /// </summary>
    // Gravity speed used for CharacterController
    private const float MIN_VERTICAL_LOOK_CLAMP = -80f;
    private const float MAX_VERTICAL_LOOK_CLAMP = 90f;
    private const float GRAVITY_SPEED = 2f;

    /// <summary>
    /// Position 3 of the rendering layers
    /// </summary>
    private const int VISIBLE_RENDERING_LAYER_ID = 3;

    /// <summary>
    /// Variables
    /// </summary>
    private InputManager inputManager;
    private CharacterController characterController;

    [Header("Movement")]
    [SerializeField]
    private float walkSpeed = 20f;
    [SerializeField]
    private float sprintSpeed = 50f;
    [Header("Camera")]
    [SerializeField]
    private float lookSpeed = 10f;
    private Transform playerCamera;
    private float verticalLookRot;

    [Header("Objects")]
    public GameObject CurrentlyEquippedObject { get; set; }
    [SerializeField]
    private Transform equippedObjectPlaceholder;

    [SerializeField]
    private AudioClip floorSpawnSound;
    [SerializeField]
    private AudioClip pickFireSound;

    private InputAction sprintAction;
    public void CompleteObjective()
    {
        CurrentlyEquippedObject = null;
        equippedObjectPlaceholder.gameObject.SetActive(false);
    }

    private void Start()
    {
        inputManager = GetComponent<InputManager>();
        characterController = GetComponent<CharacterController>();
        playerCamera = transform.GetChild(0);
        sprintAction = GetComponent<PlayerInput>().actions.FindAction("Sprint");
    }

    private void Update()
    {
        Vector3 moveDir = transform.forward * inputManager.MoveAmount.y + transform.right * inputManager.MoveAmount.x + -transform.up * GRAVITY_SPEED;
        moveDir.Normalize();

        var moveSpeed = sprintAction.IsPressed() ? sprintSpeed : walkSpeed;
        characterController.Move(Time.deltaTime *  moveSpeed * moveDir);

        // Rotate player around the y axis
        Vector3 lookDir = Vector3.up * inputManager.LookAmount.x;
        transform.Rotate(Time.deltaTime * lookSpeed * lookDir);
    }

    private void LateUpdate()
    {
        // -= pour inverser la rotation de la camera
        verticalLookRot -= inputManager.LookAmount.y * lookSpeed  * Time.deltaTime;
        verticalLookRot = Mathf.Clamp(verticalLookRot, MIN_VERTICAL_LOOK_CLAMP, MAX_VERTICAL_LOOK_CLAMP);
        playerCamera.localRotation = Quaternion.Euler(verticalLookRot, 0f, 0f);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.collider.CompareTag("Floor"))
        {
            if (hit.gameObject.layer == VISIBLE_RENDERING_LAYER_ID) return;
            // To reset
            hit.gameObject.layer = VISIBLE_RENDERING_LAYER_ID;
            AudioEvents.OnPlayAudio.Invoke(floorSpawnSound);
        }

        if(hit.collider.CompareTag("Object"))
        {
            // To reset
            if(CurrentlyEquippedObject == null)
            {
                CurrentlyEquippedObject = hit.gameObject;
                hit.transform.parent = equippedObjectPlaceholder;
                hit.transform.localPosition = Vector3.zero;
                AudioEvents.OnPlayAudio.Invoke(pickFireSound);
            }
        }

        if(hit.collider.CompareTag("Fallzone"))
        {
            Restart();
        }
    }

    private void Restart()
    {
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }
}
