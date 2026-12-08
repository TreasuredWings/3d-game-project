using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum ScoringActions {Jump, Ascend, Dash, Stomp, Grapple, Kill, Break, Refresh, Land, Hit}

public class StyleGrader : MonoBehaviour
{
    public static StyleGrader inst;

    [Header("Scoring Parameters")]
    public int StaleLimit = 5;
    public float StaleFactor = 0.6f;
    public int[] BaseScores = {0, 200, 200, 200, 200, 100, 100, 100, 100, -1000};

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
        Debug.Log("+" + toAdd);
    }

    // Add the action to the combo list. If it ends the combo, cash out the combo based on length.
    private void AddToCombo(ScoringActions action)
    {
        _comboList.Add(action);
        ComboMult += 0.1f;
        if (action == ScoringActions.Land)
        {
            if (_comboList.Count > 2)
            {
                float toAdd = BaseScores[(int) action] * ComboMult;
                Score += toAdd;
                Debug.Log("Combo Ended, Count " + _comboList.Count + ", Mult " + ComboMult + ", +" + toAdd);
            }
            ComboMult = 0.7f;
            _comboList.Clear();
        }
    }

    private void GradeCheck()
    {
        if (StyleRank < 4 && Score >= LevelManager.inst.StyleRanks[StyleRank])
        {
            StyleRank++;
        }
        else if (StyleRank > 0 && Score < LevelManager.inst.StyleRanks[StyleRank - 1])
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

    void OnEnable()
    {
        if (!_player)
        {
            _player = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        }
        if (_player)
        {
            _player.ScoreAction.AddListener(ActionPerformed);
        }

        // TODO: Subscribe to enemies, breakable walls, refresh crystals, etc (?)
    }

    void OnDisable()
    {
        if (_player)
        {
            _player.ScoreAction.RemoveListener(ActionPerformed);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
