using System.Collections.Generic;
using UnityEngine;

public enum ScoringActions {Jump, Ascend, Dash, Stomp, Grapple, Kill, Land, Hit}

public class StyleGrader : MonoBehaviour
{
    public static StyleGrader inst;

    [Header("Scoring Parameters")]
    public int StaleLimit = 5;
    public float StaleFactor = 0.6f;
    public int[] BaseScores = {0, 200, 200, 200, 200, 100, 100, -1000};
    public int ComboCountRequired = 4;
    public float ComboMultIncrease = 0.2f;

    [Header("Scriptable Object Reference")]
    public StyleEventSO StyleEvent;

    public float Score {get; private set;} = 0;

    public float StaleMult {get; private set;} = 1f;
    public float ComboMult {get; private set;} = 1f;

    public int StyleRank {get; private set;} = 0;

    private PlayerController _player;

    private List<ScoringActions> _staleList = new List<ScoringActions>{};
    private List<ScoringActions> _comboList = new List<ScoringActions>{};

    public void ActionPerformed(ScoringActions action)
    {
        AddToStale(action);
        AddToCombo(action);
        GradeCheck();
    }

    public void PointsPerSecond(ScoringActions action)
    {
        // This function will not add anything to the stale or combo lists, simply check the current score mult and add it
        Score += BaseScores[(int) action] * Time.deltaTime * StaleMult;
    }

    // Add the action to the stale list, then change the multiplier according to how stale the action is.
    private void AddToStale(ScoringActions action)
    {
        if (action == ScoringActions.Land)
        {
            return;
        }

        _staleList.Add(action);
        if (_staleList.Count > StaleLimit)
        {
            _staleList.RemoveAt(0);
        }
        StaleMult = 1f;
        for (int i = _staleList.Count - 2; i > -1; i--)
        {
            if (_staleList[i] == action)
            {
                StaleMult *= StaleFactor;
            }
        }
        float toAdd = BaseScores[(int) action] * StaleMult;
        Score += toAdd;
        Debug.Log(action.ToString() + " +" + toAdd);
    }

    // Add the action to the combo list. If it ends the combo, cash out the combo based on length.
    private void AddToCombo(ScoringActions action)
    {
        _comboList.Add(action);
        if (_comboList.Count > ComboCountRequired)
        {
            ComboMult += ComboMultIncrease;
        }
        if (action == ScoringActions.Land)
        {
            if (_comboList.Count >= ComboCountRequired)
            {
                float toAdd = BaseScores[(int) action] * ComboMult;
                Score += toAdd;
                Debug.Log("Combo Ended, Count " + _comboList.Count + ", Mult " + ComboMult + ", +" + toAdd);
            }
            ComboMult = 1f;
            _comboList.Clear();
        }
    }

    private void GradeCheck()
    {
        while (StyleRank < 4 && Score >= LevelManager.inst.StyleRanks[StyleRank])
        {
            StyleRank++;
        }
        
        while (StyleRank > 0 && Score < LevelManager.inst.StyleRanks[StyleRank - 1])
        {
            StyleRank--;
        }
    }

    public int GetScoreInt()
    {
        return (int) Score;
    }

    void Awake()
    {
        inst = this;
    }

    void Start()
    {
        
    }

    void OnEnable()
    {
        StyleEvent.ActionPerformed.AddListener(ActionPerformed);
        StyleEvent.PointsPerSecond.AddListener(PointsPerSecond);
    }

    void OnDisable()
    {
        StyleEvent.ActionPerformed.RemoveListener(ActionPerformed);
        StyleEvent.PointsPerSecond.RemoveListener(PointsPerSecond);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
