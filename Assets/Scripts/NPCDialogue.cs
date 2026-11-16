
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

    [Header("Auto Hide Settings")]

    public bool autoHideDialogue = true;
    public float dialogueDisplayTime = 5f;

    [Header("Dialogue Display")]

    public GameObject dialogueObject;
    public TMP_Text dialogueText;

    [Header("Position Settings")]

    public Vector3 dialogueOffset = new Vector3(0, 1.8f, 1.2f);
    public bool facePlayer = false;

    // Private variables

    private int currentLine = 0;
    private bool dialogueActive = false;
    private float nextClickTime = 0f;
    private float dialogueTimer = 0f;

    void Start()
    {
        if (dialogueObject != null)
        {
            dialogueObject.SetActive(false);
        }
    }

    void Update()
    {
        if (player == null || dialogueObject == null)
            return;

        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        // Close dialogue if player walks away

        if (distance > interactionDistance)
        {
            CloseDialogue();
            return;
        }

        // Update dialogue position

        if (dialogueActive)
        {
            UpdateDialoguePosition();

            // Automatic dialogue disappearance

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

        // Detect left mouse click using New Input System

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            // Click cooldown

            if (Time.time < nextClickTime)
                return;

            nextClickTime = Time.time + clickCooldown;

            // Start or advance dialogue

            if (!dialogueActive)
            {
                StartDialogue();
            }
            else
            {
                NextDialogue();
            }
        }
    }

    void StartDialogue()
    {
        if (dialogueLines.Count == 0)
            return;

        dialogueActive = true;
        currentLine = 0;

        // Start automatic hide timer

        dialogueTimer = dialogueDisplayTime;

        dialogueObject.SetActive(true);

        UpdateDialoguePosition();
        DisplayDialogue();
    }

    void NextDialogue()
    {
        currentLine++;

        // Close after final dialogue line

        if (currentLine >= dialogueLines.Count)
        {
            CloseDialogue();
            return;
        }

        // Reset automatic hide timer

        dialogueTimer = dialogueDisplayTime;

        DisplayDialogue();
    }

    void DisplayDialogue()
    {
        if (dialogueText != null)
        {
            dialogueText.text = dialogueLines[currentLine];
        }
    }

    void UpdateDialoguePosition()
    {
        // Position dialogue in front of NPC

        dialogueObject.transform.position =
            transform.TransformPoint(dialogueOffset);

        // Optional: Rotate towards player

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
        {
            dialogueObject.SetActive(false);
        }
    }
}
