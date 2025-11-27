using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Events;

[System.Serializable]
public class DialogLine
{
    public string speakerName;
    [TextArea(2, 4)]
    public string content;

    public bool isChoice;
    public string choiceAText;
    public string choiceBText;
    public int jumpToIndexA;
    public int jumpToIndexB;

    public bool triggerEvent;
    public UnityEvent onDialogFinish;
    public bool autoAdvance = false;
    public float autoAdvanceDelay = 2f;
}

public class DialogUIManager : MonoBehaviour
{
    public static DialogUIManager Instance;
    private bool blockMovementCurrent = true;

    public GameObject dialogPanel;
    public TextMeshProUGUI textName;
    public TextMeshProUGUI textContent;

    public GameObject choicePanel;
    public Button choiceAButton;
    public Button choiceBButton;
    private List<DialogLine> lines;
    private int index = 0;
    private bool isActive = false;
    public static bool isInDialog = false;
    [Header("Typing Effect")]
    [SerializeField] private float typingSpeed = 0.05f;
    private Coroutine typingCoroutine;
    private bool isTyping = false;
    private string fullLine = "";

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        dialogPanel.SetActive(false);
        choicePanel.SetActive(false);
    }

    void Update()
    {
        if (!isActive) return;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            if (isTyping)          // ⬅️ jika masih mengetik, selesaikan instan
            {
                SkipTyping();
                return;
            }

            if (choicePanel.activeSelf == false)  // tidak sedang di panel pilihan
            {
                ShowNextLine();
            }
        }
    }

    public void StartDialog(List<DialogLine> dialogLines, bool blockPlayer = true)
    {
        blockMovementCurrent = blockPlayer;
        isInDialog = blockPlayer;

        lines  = dialogLines;
        index  = 0;
        isActive = true;

        dialogPanel.SetActive(true);
        ShowNextLine();
    }

    void ShowNextLine()
    {
        if (index >= lines.Count)
        {
            EndDialog();
            return;
        }

        DialogLine line = lines[index];
        Debug.Log($"[Dialog] Menampilkan baris ke-{index}: {line.content}");
        textName.text = line.speakerName;

        // hentikan coroutine lama kalau masih jalan
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        // mulai animasi huruf
        typingCoroutine = StartCoroutine(TypeText(line));

        if (line.isChoice)
        {
            choicePanel.SetActive(true);
            choiceAButton.GetComponentInChildren<TextMeshProUGUI>().text = line.choiceAText;
            choiceBButton.GetComponentInChildren<TextMeshProUGUI>().text = line.choiceBText;

            choiceAButton.onClick.RemoveAllListeners();
            choiceBButton.onClick.RemoveAllListeners();

            choiceAButton.onClick.AddListener(() => Choose(line.jumpToIndexA));
            choiceBButton.onClick.AddListener(() => Choose(line.jumpToIndexB));
        }
        else
        {
            choicePanel.SetActive(false);
            index++;
        }

        if (line.autoAdvance && !line.isChoice)
        {
            StartCoroutine(AutoAdvanceAfterDelay(line.autoAdvanceDelay));
        }

        if (line.triggerEvent)
        {
            line.onDialogFinish?.Invoke();
        }
    }

    void Choose(int jumpIndex)
    {
        SkipTyping();
        index = jumpIndex;
        choicePanel.SetActive(false);
        ShowNextLine();
    }
    IEnumerator TypeText(DialogLine line)
    {
        isTyping = true;
        textContent.text = "";
        fullLine = line.content;

        foreach (char c in fullLine.ToCharArray())
        {
            textContent.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        typingCoroutine = null;
    }

    void SkipTyping()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        textContent.text = fullLine;
        isTyping = false;
        typingCoroutine = null;
    }

    void EndDialog()
    {
        isInDialog = false;
        isActive = false;
        dialogPanel.SetActive(false);
        choicePanel.SetActive(false);
    }
    
    IEnumerator AutoAdvanceAfterDelay(float delay)
    {
        while (isTyping) yield return null;
        yield return new WaitForSeconds(delay);

        if (choicePanel.activeSelf == false)
            ShowNextLine();
    }
}