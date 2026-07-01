using UnityEngine;
using System;
using System.Collections;

public enum PlayerRole
{
    Hider,
    Searcher
}

public enum Gamestate
{
    RoleAssign,
    HidePhase,
    SearchPhase,
    ResultPhase
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Gamestate CurrentState { get; private set; }
    public PlayerRole AssignedRole { get; private set; }

    public event Action<Gamestate> OnStateChanged;
    public event Action OnSearcherHit; // คนหาโดนยิง ให้ PlayerFreezeStatus ฟัง

    private float hideTimeLimit = 10f;
    private float searchTimeLimit = 30f;
    private int clothTotal = 10;
    private int clothCollected = 0;
    private int clothInventory;

    void Awake()
    {
        clothInventory = clothTotal;

        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        ChangeState(Gamestate.RoleAssign);
    }

    public void ChangeState(Gamestate newState)
    {
        CurrentState = newState;
        Debug.Log("=== State เปลี่ยนเป็น: " + newState + " ===");

        switch (newState)
        {
            case Gamestate.RoleAssign:
                HandleRoleAssign();
                break;
            case Gamestate.HidePhase:
                StartCoroutine(HandleHidePhase());
                break;
            case Gamestate.SearchPhase:
                StartCoroutine(HandleSearchPhase());
                break;
            case Gamestate.ResultPhase:
                HandleResultPhase();
                break;
        }

        OnStateChanged?.Invoke(newState);
    }

    void HandleRoleAssign()
    {
        int roll = UnityEngine.Random.Range(0, 2);
        AssignedRole = (roll == 0) ? PlayerRole.Hider : PlayerRole.Searcher;

        Debug.Log("สุ่ม Role ได้: " + AssignedRole);
        ChangeState(Gamestate.HidePhase);
    }

    IEnumerator HandleHidePhase()
    {
        Debug.Log("เริ่มเฟส HidePhase: มีเวลา " + hideTimeLimit + " วินาที");
        float timeLeft = hideTimeLimit;

        while (timeLeft > 0 && CurrentState == Gamestate.HidePhase)
        {
            yield return null;
            timeLeft -= Time.deltaTime;
        }

        if (CurrentState == Gamestate.HidePhase)
        {
            ChangeState(Gamestate.SearchPhase);
        }
    }

    IEnumerator HandleSearchPhase()
    {
        Debug.Log("เริ่มเฟส SearchPhase: มีเวลา " + searchTimeLimit + " วินาที");
        float timeLeft = searchTimeLimit;

        while (timeLeft > 0 && CurrentState == Gamestate.SearchPhase)
        {
            yield return null;
            timeLeft -= Time.deltaTime;
        }

        if (CurrentState == Gamestate.SearchPhase)
        {
            Debug.Log("หมดเวลาค้นหา! คนซ่อนชนะ");
            ChangeState(Gamestate.ResultPhase);
        }
    }

    void HandleResultPhase()
    {
        Debug.Log("จบเกม! ผลลัพธ์: " +
            (clothCollected >= clothTotal ? "คนหาชนะ" : "คนซ่อนชนะ"));
    }

    // ===== Public method ให้ script อื่นเรียกเข้ามา =====

    public bool TryPlaceCloth()
    {
        if (clothInventory <= 0)
        {
            Debug.Log("ผ้าหมดแล้ว ไม่มีให้ซ่อนเพิ่ม");
            return false;
        }

        clothInventory--;
        Debug.Log("ซ่อนผ้าไปแล้ว 1 ชิ้น เหลือในมือ: " + clothInventory);
        return true;
    }

    public void OnClothFound()
    {
        clothCollected++;
        Debug.Log("เก็บผ้าได้: " + clothCollected + "/" + clothTotal);

        if (clothCollected >= clothTotal)
        {
            ChangeState(Gamestate.ResultPhase);
        }
    }

    public void NotifySearcherHit()
    {
        Debug.Log("คนหาโดนยิง! กำลังแจ้ง freeze...");
        OnSearcherHit?.Invoke();
    }

    public void OnConfirmHideEarly()
    {
        if (CurrentState == Gamestate.HidePhase)
        {
            ChangeState(Gamestate.SearchPhase);
        }
    }
}