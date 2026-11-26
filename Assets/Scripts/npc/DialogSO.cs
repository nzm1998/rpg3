using UnityEngine;
[CreateAssetMenu(fileName = "DialogSo", menuName = "DialogSO")]
public class DialogSO : ScriptableObject
{

    public DialogLine[] dialogLines;
    public DialogOption[] dialogOptions;
}
[System.Serializable]
public class DialogLine
{
    public ActorSO speaker;
    [TextArea(3, 5)] public string text;
}
[System.Serializable]
public class DialogOption
{
    public string optionText;
    public DialogSO nextDialogSO;
}