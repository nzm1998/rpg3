
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogManager : MonoBehaviour
{
    public Image face;
    public TMP_Text name;
    public TMP_Text diaglogText;
   DialogSO currentDialogSO;
    int dialogIndex;
    public static DialogManager Instance;
    public bool isDialogActive = false;
    public CanvasGroup canvasGroup;
    public Button[] options;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        foreach (var item in options)
        {
            item.gameObject.SetActive(false);
        }
    }
    public void StartDialog(DialogSO dialogSO)
    {
        dialogIndex = 0;
        currentDialogSO = dialogSO;
        isDialogActive = true;
           canvasGroup.alpha = 1;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        ShowDialog();

    }
    private void ShowDialog()
    {
        DialogLine dialogLine = currentDialogSO.dialogLines[dialogIndex];
        face.sprite = dialogLine.speaker.sprite;
        dialogIndex++;
        name.text = dialogLine.speaker.actorName;
        diaglogText.text = dialogLine.text;
    }
    public void AdvanceDialog()
    {
        if (dialogIndex < currentDialogSO.dialogLines.Length)
        {
            ShowDialog();
        }
        else
        {
            ShowChoices();
        }
    }
    private void ShowChoices()
    {
        ClearChoice();
        if (currentDialogSO.dialogOptions.Length > 0)
        {
            for (int i = 0; i < currentDialogSO.dialogOptions.Length; i++)
            {
                var option = currentDialogSO.dialogOptions[i];
                options[i].gameObject.SetActive(true);
                options[i].gameObject.GetComponentInChildren<TMP_Text>().text = option.optionText;
                options[i].onClick.AddListener(() => ChooseOption(option.nextDialogSO));
            }
        }
        else
        {
            EndDialog();
        }
    }
    private void ChooseOption(DialogSO dialogSO)
    {
        if (dialogSO == null)
        {
            EndDialog();
        }
        else
        {
            ClearChoice();
            StartDialog(dialogSO);
        }
    }
    private void EndDialog()
    {
        isDialogActive = false;
        ClearChoice();
   canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
private void ClearChoice()
    {
           foreach (var item in options)
        {
            item.gameObject.SetActive(false);
            item.onClick.RemoveAllListeners();
        }
    }
}
