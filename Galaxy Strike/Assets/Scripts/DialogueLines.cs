using TMPro;
using UnityEngine;

public class DialogueLines : MonoBehaviour
{
    [SerializeField] TMP_Text dialogueText;
    [SerializeField] string[] dialogueLines;

    int currentLineIndex = 0;
    public void NextDialogue()
    {
        currentLineIndex++;
        dialogueText.text = dialogueLines[currentLineIndex];
    }

}
