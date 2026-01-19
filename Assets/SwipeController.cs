using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SwipeController : MonoBehaviour, IEndDragHandler
{
    // variables
    [SerializeField] int maxPage;
    int currentPage;
    Vector3 targetPos;
    [SerializeField] Vector3 pageStep;
    [SerializeField] RectTransform levelPagesRect;

    [SerializeField] float tweenTime;
    [SerializeField] LeanTweenType tweenType;
    float dragThreshold;

    [SerializeField] float transitionTime = 0.5f;

    [SerializeField] Image Preview1;
    [SerializeField] Image Preview2;
    [SerializeField] Image Preview3;

    // once the game starts running
    private void Awake()
    {
        currentPage = 1;
        targetPos = levelPagesRect.localPosition;
        dragThreshold = Screen.width / 25; // how far you need to drag
        UpdatePage();
    }

    public void Next()
    {
        if (currentPage < maxPage)
        {
            currentPage++;
            targetPos += pageStep;
            MovePage();
        }

    }

    public void Previous()
    {
        if (currentPage > 1)
        {
            currentPage--;
            targetPos -= pageStep;
            MovePage();
        }
    }

    void MovePage()
    {
        // move the page with transition
        levelPagesRect.LeanMoveLocal(targetPos, tweenTime).setEase(tweenType);
        UpdatePage();
    }
    
    void UpdatePage()
    {
        // go through each page
        for (int i = 0; i < levelPagesRect.childCount; i++)
        {
            RectTransform page = levelPagesRect.GetChild(i).GetComponent<RectTransform>();
            if (i + 1 == currentPage) // Check for current page
            {
                LeanTween.moveLocalY(page.gameObject, -120, transitionTime).setEase(tweenType);
                Preview1.gameObject.SetActive(false);
                Preview2.gameObject.SetActive(false);
                Preview3.gameObject.SetActive(true);
            }
            else if (i + 3 == currentPage || i - 1 == currentPage) // Check for a page 2 pages away
            {
                LeanTween.moveLocalY(page.gameObject, -1000, transitionTime).setEase(tweenType);
                Preview1.gameObject.SetActive(true);
                Preview2.gameObject.SetActive(false);
                Preview3.gameObject.SetActive(false);
            }
            else if (i + 2 == currentPage || i == currentPage) // Check for a page 1 page away
            {
                LeanTween.moveLocalY(page.gameObject, -200, transitionTime).setEase(tweenType);
                Preview1.gameObject.SetActive(false);
                Preview2.gameObject.SetActive(true);
                Preview3.gameObject.SetActive(false);
            }
            
        }
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        // position x is where the mouse is, press position x is where the orginal click was
        // is this value is greater than the drag threshold
        if (Mathf.Abs(eventData.position.x - eventData.pressPosition.x) > dragThreshold)
        {
            // if going backwards, do previous() else do next();
            if (eventData.position.x > eventData.pressPosition.x) Previous();
            else Next();
        }
        else
        {
            // go back to regular position
            MovePage();
        }
    }
}