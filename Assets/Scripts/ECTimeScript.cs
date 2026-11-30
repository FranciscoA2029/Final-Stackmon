using UnityEngine;

public class TimerScript : MonoBehaviour
{
    int _timeMax = 60;
    int _timeStep = 1;
    int _currentTime = 0;
    bool _done = false;

    public TimerScript(int timeMax, int timeStep)
    {
        _timeMax = timeMax;
        _timeStep = timeStep;
        _currentTime = 0;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _currentTime += _timeStep;
        if (_currentTime >= _timeMax)
        {
            _done = true;
        }
    }

    public bool Signal()
    {
        return _done;
    }
    
    
}
