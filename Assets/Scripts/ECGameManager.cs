using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using TMPro;

public class GameManager : MonoBehaviour
{
    bool debug;
    
    private PlayerInput _playerInput;
    Vector2 WorldMousePos;
    Vector2 ScreenMousePos;
    [SerializeField] CardPack _cardPack;
    [SerializeField] FTA_CardBaseScript _enemySpawns;
    private List<CardPack> _cardPacks;
    private List<FTA_CardBaseScript> _cards;

    //timer attributes
    float _time = 0;
    [SerializeField] float _timeMax;
    [SerializeField] float _timeStep;

    int _round;
    float spacing = 2f;

    [SerializeField] TextMeshProUGUI _debugText1;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        debug = true;
        _playerInput = GetComponent<PlayerInput>();
        _cardPacks = new  List<CardPack>();
        _cards = new List<FTA_CardBaseScript>();
        if (debug)
        {
            _debugText1.gameObject.SetActive(true);
            _debugText1.text = "Pre-Round";
        }
        else
        {
            _debugText1.gameObject.SetActive(false);
        }
        ResetTimer();
    }

    // Update is called once per frame
    void Update()
    {
        
        WorldMousePos = Mouse.current.position.ReadValue();
        ScreenMousePos = Camera.main.ScreenToWorldPoint(WorldMousePos);
        
        if (_playerInput.actions["Restart"].triggered)
        {
            Debug.Log("restarting");
            RestartLevel();
        }

        if (_playerInput.actions["Spawn"].triggered)
        {
            //Debug.Log("X: " + ScreenMousePos.x + ", Y: " + ScreenMousePos.y);
            SpawnCardPack();
        }

        
        //uncomment if need check mouse position on screen
        // if (Mouse.current.leftButton.wasPressedThisFrame)
        // {
        //     Debug.Log(ScreenMousePos);
        // }
        
        UpdateTime();

    }

    void SpawnCardPack()
    {
        _cardPacks.Add(Instantiate(_cardPack, new Vector3(ScreenMousePos.x, ScreenMousePos.y, 0), Quaternion.identity));
        Debug.Log(_cardPacks.Count);
    }

    public void AddCard(FTA_CardBaseScript card)
    {
        _cards.Add(card);
        Debug.Log(_cards.Count);
    }

    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void UpdateTime()
    {
        _time += _timeStep* Time.deltaTime;
        if (_time >= _timeMax)
        {
            _time = 0;
            UpdateRound();
        }
    }
    
    void ResetTimer()
    {
        _time = 0;
    }

    void UpdateRound()
    {
        _round++;
        for (int i = 0; i < _round; i++)
        {
            float _x = (i - (_round - 1) / 2f) * spacing;
            SpawnEnemy(_x, -3.5f);
        }
        _debugText1.text = "Round " + _round;
    }

    void SpawnEnemy(float posX, float posY)
    {
        Instantiate(_enemySpawns,  new Vector3(posX, posY, 0), Quaternion.identity);
    }

}
