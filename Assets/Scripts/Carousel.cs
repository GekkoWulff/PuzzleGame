using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Carousel : MonoBehaviour
{
    private SpriteRenderer carouselSpriteRenderer;
    public Sprite frameOne;
    public Sprite frame2;
    public Sprite frame3;
    public Sprite frame4;
    public int currentFrame;

    public bool isTimeToTurn = true;
    private float timeBetweenTurns = 1f;
    private Coroutine countdownCoroutine;
    

    public void Awake()
    {
        carouselSpriteRenderer = GetComponent<SpriteRenderer>();
        isTimeToTurn = true;
    }

    public Sprite getCurrentSprite()
    {
        if (currentFrame == 1)
            return frameOne;
        if (currentFrame == 2)
            return frame2;
        if (currentFrame == 3)
            return frame3;
        if (currentFrame == 4)
            return frame4;
        else
        {
            return frameOne;
        }
    }

    public void Update()
    {
        if (isTimeToTurn)
        {
            Debug.Log("turn");
            countdownCoroutine = StartCoroutine(CountdownUntilTurn());
        }
    }
    IEnumerator CountdownUntilTurn() {
        isTimeToTurn = false;
        yield return new WaitForSeconds(timeBetweenTurns);
        TurnCarousel();
        isTimeToTurn = true;
    }


    public void TurnCarousel()
    {
        if (currentFrame < 4)
        {
            currentFrame++;
        }
        else
        {
            currentFrame = 1;
        }
        carouselSpriteRenderer.sprite = getCurrentSprite();
    }
}
