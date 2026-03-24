using UnityEngine;

public class ClickManager : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if(Physics.Raycast(ray, out hit))
            {
                if (hit.collider.CompareTag("Cannon"))
                {
                    Cannon cannon = hit.collider.GetComponent<Cannon>();

                    if (cannon != null)
                    {
                        // Only can click on cannon on row 1
                        if (cannon.gridY != 0)
                            return;
                        
                        //if have tutorial data
                        if (TutorialSpotlight.Instance.tutorialActive)
                        {
                            //double check target
                            if (TutorialSpotlight.Instance.IsValidTarget(cannon))
                            {
                                if (GameManager.Instance.debugMode)
                                    Debug.Log($"Clicked on target Tutorial Object!  {cannon.name}");

                                TutorialSpotlight.Instance.OnTargetClicked(cannon);
                            }
                            else
                            {
                                return;
                            }
                        }
                        if (GameManager.Instance.debugMode)
                        {
                            Debug.Log("Clicked Cannon column X : " + cannon.gridX);
                            Debug.Log("Clicked Cannon column Y : " + cannon.gridY);
                        }

                        SFXManager.Instance.PlaySFX("Cannon_Select");

                        CannonGridManager.Instance.SelectCannon(cannon);
                    }
                }
            }
        }
    }
}
