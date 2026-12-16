using System;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public static Timer inst;

    public int TimeRank {get; private set;} = 4;

    public float CurrentTime {get; private set;} = 0f;
    private bool _active = false;

    public void StartTimer()
    {
        _active = true;
    }

    public void EndTimer()
    {
        _active = false;
    }

    public TimeSpan GetTimeSpan()
    {
        return TimeSpan.FromSeconds(CurrentTime);
    }

    public string GetTimeString()
    {
        TimeSpan ts = TimeSpan.FromSeconds(CurrentTime);
        return ts.ToString(@"mm\:ss\.fff");
    }

    public static string ConvertToTimeString(float f)
    {
        TimeSpan ts = TimeSpan.FromSeconds(f);
        return ts.ToString(@"mm\:ss\.fff");
    }

    void Awake()
    {
        inst = this;
    }

    // Update is called once per frame
    void Update()
    {
        if (_active)
        {
            CurrentTime += Time.deltaTime;
        }

        // Time grading
        if (TimeRank > 0 && CurrentTime > LevelManager.inst.TimeRanks[TimeRank - 1])
        {
            TimeRank--;
        }
    }
}
