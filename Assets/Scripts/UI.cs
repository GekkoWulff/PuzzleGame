using UnityEngine;

public class UI : MonoBehaviour
{
    public CanvasGroup NumberPanelCanvasGroup;
    
    
    public void ShowNumberPanel()
    {
        CanvasGroupDisplayer.Show(NumberPanelCanvasGroup);
    }

    public void HideNumberPanel()
    {
        CanvasGroupDisplayer.Hide(NumberPanelCanvasGroup);
    }
}
