using UnityEngine;

public class OpenSkillTree : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public bool isSkillTreeOpen;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("OpenSkillTree"))
        {
            if (!isSkillTreeOpen)
            {
                isSkillTreeOpen = true;
                canvasGroup.alpha = 1;
                canvasGroup.blocksRaycasts = true;
                Time.timeScale = 0;
            }
            else
            {
                  isSkillTreeOpen = false;
                canvasGroup.alpha = 0;
                canvasGroup.blocksRaycasts = false;
                Time.timeScale = 1;
            }
        }

    }
}
