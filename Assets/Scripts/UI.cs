using UnityEngine;

public class UI : MonoBehaviour
{
    public CanvasGroup NumberPanelCanvasGroup;
    public CanvasGroup KeyCanvasGroup;
    public CanvasGroup EndGameCanvasGroup;

    public bool isNumberPanelShowing = false;
    public bool hasKey = false;
    
    public void ShowNumberPanel()
    {
        CanvasGroupDisplayer.Show(NumberPanelCanvasGroup);
        isNumberPanelShowing = true;
    }

    public void HideNumberPanel()
    {
        CanvasGroupDisplayer.Hide(NumberPanelCanvasGroup);
        isNumberPanelShowing = false;
    }

    public bool getIsNumberPanelShowing()
    {
        return isNumberPanelShowing;
    }

    public void getKey()
    {
        hasKey = true;
        CanvasGroupDisplayer.Show(KeyCanvasGroup);
    }

    public void endGame()
    {
        CanvasGroupDisplayer.Hide(KeyCanvasGroup);
        CanvasGroupDisplayer.Show(EndGameCanvasGroup);
    }
    
}
