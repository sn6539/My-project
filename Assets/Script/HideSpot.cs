using UnityEngine;

public class HideSpot : MonoBehaviour, IInteractable
{
    public string spotName = "จุดซ่อน";
    public bool hasCloth = false;
    private bool alreadyChecked = false;

    public void Interact()
    {
        switch (GameManager.Instance.CurrentState)
        {
            case Gamestate.HidePhase:
                if (GameManager.Instance.AssignedRole == PlayerRole.Hider)
                {
                    TryHideClothHere();
                }
                else
                {
                    Debug.Log("คุณเป็น Searcher ตอนนี้ยังซ่อนผ้าไม่ได้");
                }
                break;

            case Gamestate.SearchPhase:
                if (GameManager.Instance.AssignedRole == PlayerRole.Searcher)
                {
                    TrySearchHere();
                }
                else
                {
                    Debug.Log("คุณเป็น Hider ตอนนี้ค้นหาไม่ได้");
                }
                break;

            default:
                Debug.Log("ตอนนี้ยัง interact จุดนี้ไม่ได้");
                break;
        }
    }

    void TryHideClothHere()
    {
        if (hasCloth)
        {
            Debug.Log(spotName + " มีผ้าซ่อนอยู่แล้ว เลือกจุดอื่น");
            return;
        }

        bool success = GameManager.Instance.TryPlaceCloth();

        if (success)
        {
            hasCloth = true;
            Debug.Log("ซ่อนผ้าไว้ที่ " + spotName + " เรียบร้อย");
        }
    }

    void TrySearchHere()
    {
        if (alreadyChecked)
        {
            Debug.Log(spotName + " ถูกค้นไปแล้ว");
            return;
        }

        alreadyChecked = true;

        if (hasCloth)
        {
            Debug.Log(spotName + " เจอผ้า!");
            GameManager.Instance.OnClothFound();
        }
        else
        {
            Debug.Log(spotName + " ไม่มีอะไร");
        }
    }
}