using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class Dialogue : MonoBehaviour
{
    [SerializeField] DialogueText dialogueText;
    public TextMeshProUGUI dialoguePanelText;
    int index = 0;
    public float textSpeed;
    void Start()
    {
        dialoguePanelText.text = string.Empty;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Space))
        {
            dialoguePanelText.text = string.Empty;
            StartDialogue(index);
            index++;
        }

    }

    void StartDialogue(int index)
    {
        StartCoroutine(DialogueBox(index));
    }

    IEnumerator DialogueBox(int i)
    {
        foreach(char c in dialogueText.dialogueText[i].ToCharArray())
        {
            dialoguePanelText.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
        yield return null;

        
    }

}

[System.Serializable]

public class DialogueText
{
    [TextArea] public string[] dialogueText;
    public string npc;

}
