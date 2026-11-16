
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;

public class NPCDialogue : MonoBehaviour
{
    [Header("Dialogue List")]
    [TextArea(2, 5)]
    public List<string> dialogueLines = new List<string>()
    {
        "Hello there!",
        "How are you?",
        "Have a nice day!"
    };

    [Header("Player Settings")]
    public Transform player;
    public float interactionDistance = 4f;

    [Header("Click Settings")]
    public float clickCooldown = 0.5f;
    public Camera playerCamera;

    [Header("Auto Hide Settings")]
    public bool autoHideDialogue = true;
    public float dialogueDisplayTime = 5f;

    [Header("Dialogue Display")]
    public GameObject dialogueObject;
    public TMP_Text dialogueText;

    [Header("Position Settings")]
    public Vector3 dialogueOffset = new Vector3(0, 1.8f, 1.2f);
    public bool facePlayer = false;

    private int currentLine = 0;
    private bool dialogueActive = false;
    private float nextClickTime = 0f;
    private float dialogueTimer = 0f;

    void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;

        if (dialogueObject != null)
            dialogueObject.SetActive(false);
    }

    void Update()
    {
        if (player == null || dialogueObject == null)
            return;

        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        if (distance > interactionDistance)
        {
            CloseDialogue();
            return;
        }

        if (dialogueActive)
        {
            UpdateDialoguePosition();

            if (autoHideDialogue)
            {
                dialogueTimer -= Time.deltaTime;

                if (dialogueTimer <= 0f)
                {
                    CloseDialogue();
                    return;
                }
            }
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (Time.time < nextClickTime)
                return;

            if (playerCamera == null)
                return;

            Ray ray = playerCamera.ScreenPointToRay(
                Mouse.current.position.ReadValue()
            );

            if (Physics.Raycast(ray, out RaycastHit hit, 100f))
{
    Debug.Log("I clicked: " + hit.collider.name);

    NPCDialogue clickedNPC =
        hit.collider.GetComponentInParent<NPCDialogue>();

    if (clickedNPC == null)
    {
        Debug.Log("This object has no NPCDialogue component in its parents!");
    }
    else
    {
        Debug.Log("NPC detected: " + clickedNPC.name);
    }

                if (clickedNPC == this)
                {
                    nextClickTime = Time.time + clickCooldown;

                    if (!dialogueActive)
                        StartDialogue();
                    else
                        NextDialogue();
                }
            }
        }
    }

    void StartDialogue()
    {
        if (dialogueLines.Count == 0)
            return;

        dialogueActive = true;
        currentLine = 0;
        dialogueTimer = dialogueDisplayTime;

        dialogueObject.SetActive(true);

        UpdateDialoguePosition();
        DisplayDialogue();
    }

    void NextDialogue()
    {
        currentLine++;

        if (currentLine >= dialogueLines.Count)
        {
            CloseDialogue();
            return;
        }

        dialogueTimer = dialogueDisplayTime;
        DisplayDialogue();
    }

    void DisplayDialogue()
    {
        if (dialogueText != null)
            dialogueText.text = dialogueLines[currentLine];
    }

    void UpdateDialoguePosition()
    {
       dialogueObject.transform.localPosition = Vector3.zero;

        if (facePlayer)
        {
            Vector3 direction =
                dialogueObject.transform.position - player.position;

            if (direction.sqrMagnitude > 0.001f)
            {
                dialogueObject.transform.rotation =
                    Quaternion.LookRotation(direction);
            }
        }
    }

    void CloseDialogue()
    {
        dialogueActive = false;
        currentLine = 0;
        dialogueTimer = 0f;

        if (dialogueObject != null)
            dialogueObject.SetActive(false);
    }
}
