using System;
using System.Net.Mime;
using UnityEditor.UI;
using UnityEngine;
using UnityEngine.UI;
using Image = UnityEngine.UI.Image;

public class NumberInputPanel : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int CurrentState = 0;

    public Image PanelImage;

    public Sprite Input0;
    public Sprite Input1;
    public Sprite Input2;
    public Sprite Input3;
    public Sprite Input4;
    public Sprite Input5;
    public Sprite Input6;
    public Sprite Input7;
    public Sprite Input8;
    public Sprite Input9;

    public void Awake()
    {
        PanelImage = GetComponent<Image>();
        PanelImage.sprite = Input0;
    }

    public void UpdateState(int input)
    {
        CurrentState = input;
        Debug.Log("current state is " + input);
        UpdateImage(input);
    }

    public void UpdateImage(int input)
    {
        if (input == 0)
            PanelImage.sprite = Input0;
        else if (input == 1)
            PanelImage.sprite = Input1;
        else if (input == 2)
            PanelImage.sprite = Input2;
        else if (input == 3)
            PanelImage.sprite = Input3;
        else if (input == 4)
            PanelImage.sprite = Input4;
        else if (input == 5)
            PanelImage.sprite = Input5;
        else if (input == 6)
            PanelImage.sprite = Input6;
        else if (input == 7)
            PanelImage.sprite = Input7;
        else if (input == 8)
            PanelImage.sprite = Input8;
        else if (input == 9)
            PanelImage.sprite = Input9;
    }

    public int getCurrentState()
    {
        return CurrentState;
    }
    void Start()
    {
       

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
