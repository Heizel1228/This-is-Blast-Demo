using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TutorialUI : MonoBehaviour
{
    public RectTransform fingerPointImgRect;
    public TMP_Text messageText;
    public bool needmessageText;
    public GameObject fingerPointObj;
    public bool needFingerPoint;
    public Image fingerPointImg;

    [Header("Tutorial Plane State")]
    public GameObject Tutorial_Plane;
    public bool needTutorialUI;
    public TMP_Text Tutorial_PlaneTopText;
    public TMP_Text Tutorial_PlaneBottomText;

    public static TutorialUI Instance;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        OnOffTutorialPlane(false); 
    }


    public void Show(TutoirialStepData step)
    {
        OnOffUI(true);

        //messageText.text = step.belowMessage;
        ShowText(step);
    }

    public void SetPositionNearTarget(Transform target, Vector2 offset)
    {
        Vector3 screenPos = Camera.main.WorldToScreenPoint(target.position);

        //fingerPointImgRect.position = screenPos + new Vector3(offset.x, offset.y, 0);
        fingerPointObj.transform.position = screenPos + new Vector3(offset.x, offset.y, 0);
    }

    public void ShowText(TutoirialStepData step)
    {

        if (step.belowMessagePlacement)
        {
            needmessageText = true;
            messageText.text = step.belowMessage;
        }

        if (step.needTutorialUI)
        {
            needTutorialUI = true;

            if (step.Tutorial_PlaneTopMessagePlacement)
            {
                Tutorial_PlaneTopText.text = step.Tutorial_PlaneTopMessage;
            }

            if (step.Tutorial_PlaneBottomMessagePlacement)
            {
                Tutorial_PlaneBottomText.text = step.Tutorial_PlaneBottomMessage;
            }
        }    
    }

    public void OnOffUI(bool value)
    {
        if (needmessageText)
        {
            messageText.gameObject.SetActive(value);
        }

    }

    public void OnOffFingerPoint(bool value)
    {
        if(needFingerPoint)
            fingerPointImg.gameObject.SetActive(value);
    }

    public void OnOffTutorialPlane(bool value)
    {
        Tutorial_Plane.SetActive(value);
    }
}
