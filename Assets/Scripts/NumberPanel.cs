using System;
using System.Collections.Generic;
using UnityEngine;

public class NumberPanel : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public UI UI;
    
    public NumberInputPanel Panel1;
    public NumberInputPanel Panel2;
    public NumberInputPanel Panel3;
    public NumberInputPanel Panel4;
    
    public int CurrentPanel = 1;
    public bool isPanelFull = false;
    public string CorrectCode = "3854";
    
    //List<NumberInputPanel> PanelList = new List<NumberInputPanel> {Panel1, Panel2, Panel3, Panel4};

    public void Awake()
    {
        CorrectCode = "3854";
    }

    public void OnButton1Clicked()
    {
        if (isPanelFull)
            return;
        Debug.Log("button 1 pressed");
        GetCurrentPanel().UpdateState(1);
        AddToCurrentPanel();
    }
    
    public void OnButton2Clicked()
    {
        if (isPanelFull)
            return;
        Debug.Log("button 1 pressed");
        GetCurrentPanel().UpdateState(2);
        AddToCurrentPanel();
    }
    
    public void OnButton3Clicked()
    {
        if (isPanelFull)
            return;
        Debug.Log("button 1 pressed");
        GetCurrentPanel().UpdateState(3);
        AddToCurrentPanel();
    }
    
    public void OnButton4Clicked()
    {
        if (isPanelFull)
            return;
        Debug.Log("button 1 pressed");
        GetCurrentPanel().UpdateState(4);
        AddToCurrentPanel();
    }
    
    public void OnButton5Clicked()
    {
        if (isPanelFull)
            return;
        Debug.Log("button 1 pressed");
        GetCurrentPanel().UpdateState(5);
        AddToCurrentPanel();
    }
    
    public void OnButton6Clicked()
    {
        if (isPanelFull)
            return;
        Debug.Log("button 1 pressed");
        GetCurrentPanel().UpdateState(6);
        AddToCurrentPanel();
    }
    
    public void OnButton7Clicked()
    {
        if (isPanelFull)
            return;
        Debug.Log("button 1 pressed");
        GetCurrentPanel().UpdateState(7);
        AddToCurrentPanel();
    }
    
    public void OnButton8Clicked()
    {
        if (isPanelFull)
            return;
        Debug.Log("button 1 pressed");
        GetCurrentPanel().UpdateState(8);
        AddToCurrentPanel();
    }
    
    public void OnButton9Clicked()
    {
        if (isPanelFull)
            return;
        Debug.Log("button 1 pressed");
        GetCurrentPanel().UpdateState(9);
        AddToCurrentPanel();
    }

    public void OnDeleteButtonClicked()
    {
        subtractFromCurrentPanel();
        GetCurrentPanel().UpdateState(0);
    }
    
    public void OnExitButtonClicked()
    {
        UI.HideNumberPanel();
    }

    public void AddToCurrentPanel()
    {
        CurrentPanel++;
        if (CurrentPanel >= 5)
        {
            isPanelFull = true;
            handleLastPanel();
        }
    }

    public void subtractFromCurrentPanel()
    {
        if (CurrentPanel <= 1)
            return;
        CurrentPanel--;
        isPanelFull = false;
    }

    public void handleLastPanel()
    {
        string Code = "";
        Code += Panel1.getCurrentState().ToString();
        Code += Panel2.getCurrentState().ToString();
        Code += Panel3.getCurrentState().ToString();
        Code += Panel4.getCurrentState().ToString();
        Debug.Log(Code);
        Debug.Log(CorrectCode);
        if (Code == CorrectCode)
        {
            Debug.Log("Correct Code!");
            UI.getKey();
            UI.HideNumberPanel();
        }
    }

    public NumberInputPanel GetCurrentPanel()
    {
        if (CurrentPanel == 1)
            return Panel1;
        if (CurrentPanel == 2)
            return Panel2;
        if (CurrentPanel == 3)
            return Panel3;
        if (CurrentPanel == 4)
            return Panel4;
        else
        {
            return Panel1;
            Debug.Log("Panel out of range");
        }
    }
    
    void Start()
    {
        

    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(CurrentPanel);
    }
}
