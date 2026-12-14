using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    int _playerHealth = 10;
    PlayerInput _playerInput;
    
    
    Vector2 WorldMousePos;
    Vector2 ScreenMousePos;
    
    static bool finishStart = false;
    [SerializeField] CardPack _cardPack;
    [SerializeField] FTA_StackmonBase _enemySpawns;
    List<CardPack> _cardPacks;
    List<FTA_CardBaseScript> _cards;
    List<FTA_StackmonBase> _enemies;
    

    //timer attributes
    float _time = 0;
    [SerializeField] float _timeMax;
    [SerializeField] float _timeStep;

    float _startTime = 0;
    float _startTimeMax = 3;
    float _startTimeStep = 1;
    
    int _tutorialSteps = 0;

    int _round;
    
    float spacing = 2f;
    [SerializeField] bool _debug;
    [SerializeField] TextMeshProUGUI _gameText1;
    [SerializeField] TextMeshProUGUI _debugText1;
    [SerializeField] TextMeshProUGUI _cardInfoText1;
    [SerializeField] TextMeshProUGUI _tutorialText1;
    
    [SerializeField] GameObject _gameOverPanel;
    [SerializeField] TextMeshProUGUI _gameOverSummaryText;
    
    [SerializeField] private DamagePopup damagePopupPrefab;
    [SerializeField] private Canvas mainCanvas;
    
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip lossSoundClip;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerInput = GetComponent<PlayerInput>();
        _cardPacks = new  List<CardPack>();
        _cards = new List<FTA_CardBaseScript>();
        _enemies = new List<FTA_StackmonBase>();
        _gameText1.text = "Pre-Round";
        _gameText1.text += "\nHealth: " + _playerHealth;
        if (_debug)
        {
            _debugText1.gameObject.SetActive(true);

        }
        else
        {
            _debugText1.gameObject.SetActive(false);
        }
        _gameOverPanel.SetActive(false);
        SpawnBaseCardPack();
        //ResetTimer();
    }

    // Update is called once per frame
    void Update()
    {
        
        WorldMousePos = Mouse.current.position.ReadValue();
        ScreenMousePos = Camera.main.ScreenToWorldPoint(WorldMousePos);
        
        if (_playerInput.actions["Restart"].triggered)
        {
            //Debug.Log("restarting");
            RestartLevel();
        }

        if (_debug)
        {
            if (_playerInput.actions["Spawn"].triggered)
            {
                //Debug.Log("X: " + ScreenMousePos.x + ", Y: " + ScreenMousePos.y);
                SpawnCardPack(ScreenMousePos.x, ScreenMousePos.y);
            }
        }


        //uncomment if need check mouse position on screen
        // if (Mouse.current.leftButton.wasPressedThisFrame)
        // {
        //     Debug.Log(ScreenMousePos);
        // }


        if (!finishStart)
        {
            
            if (_tutorialSteps == 0)
            {
                _tutorialText1.transform.position = new Vector3(0, -4, 0);
                _tutorialText1.text =
                    "Welcome to Stackmons! \nRight Click on the Card Pack to Unlock Your First Stackmon!";
                _tutorialText1.gameObject.SetActive(true);
                _tutorialSteps++;

            }
            else if (_cards.Count == 3 && _tutorialSteps == 1)
            {
                _tutorialText1.text =
                    "Good Job! \n Now Drag Your New Stackmon on Top of a Bush Card to Get Berries!";
                _tutorialSteps++;
            }else if (_cards.Count > 3 && _tutorialSteps == 2)
            {
                _tutorialText1.text = "Now Drag the Berry Card on Top of Your Stackmon to Feed it!"+
                                      "\n Feeding Stackmon Will Increase Its XP! \n If Your Stackmon Has Enough HP, It'll Evolve and Grow Stronger!"+
                                      "\nTry Feeding Your Stackmon All The Berries!"
                                      ;
                _tutorialSteps++;
            }else if (_cards.Count <= 1 && _tutorialSteps == 3)
            {
                _tutorialText1.text = "Congradulations! You Have Finished the Tutorial! Try to Survive As Long As Possible! Good Luck!";
                _startTime += _startTimeStep* Time.deltaTime;
                if (_startTime >= _startTimeMax)
                {
                    finishStart = true;
                    _tutorialText1.text = "";
                }

                _time = _timeMax;
            }
            
        }
        else
        {
            UpdateTime();
        }

        TextUpdate();

    }





    void SpawnBaseCardPack()
    {
        CardPack newCardPack = Instantiate(_cardPack, new Vector3(0, 0, 0), Quaternion.identity);
        newCardPack.FillBaseCards();
        _cardPacks.Add(newCardPack);
        
    }

    public void SpawnCardPack(float posx, float posy)
    {
        CardPack newCardPack = Instantiate(_cardPack, new Vector3(posx,posy, 0), Quaternion.identity);
        newCardPack.Randomize();
        _cardPacks.Add(newCardPack);
    }

    public void AddCard(FTA_CardBaseScript card)
    {
        _cards.Add(card);
        //Debug.Log(_cards.Count);
    }

    public void DeleteCard(FTA_CardBaseScript card)
    {
        _cards.Remove(card);
    }

    void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        _time = 0;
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
        UpdateHealth();
        for (int i = 0; i < _round; i++)
        {
            float _x = (i - (_round - 1) / 2f) * spacing;
            SpawnEnemy(_x, -3f);
        }
        
    }

    void TextUpdate()
    {
        _gameText1.text = "Round " + _round;
        if (finishStart)
        {
            _gameText1.text += "\nNext Round Starts in: " + (_timeMax - (int)_time);
        }

        _gameText1.text += "\nHealth: " + _playerHealth;
        _debugText1.text = "Total Cards on Field: " + _cards.Count;
    }

    void SpawnEnemy(float posX, float posY)
    {
        FTA_StackmonBase newEnemy = Instantiate(_enemySpawns, new Vector3(posX, posY, 0), Quaternion.identity);
        newEnemy.Scaling(_round);
        _enemies.Add(newEnemy);
    }
    
    public void DeleteEnemies(FTA_StackmonBase card)
    {
        _enemies.Remove(card);
    }
    
    void UpdateHealth()
    {
        if (_enemies.Count > 0)
        {
            _playerHealth-=_enemies.Count;
            if (_playerHealth <= 0)
            {
                GameOver();
            }
        }
    }

    void GameOver()
    {
        audioSource.PlayOneShot(lossSoundClip);
        _gameOverPanel.SetActive(true);
        _gameOverSummaryText.text = "Game Over! \nCongrats! You've Survived " + _round + " Rounds!\n Press 'R' to Restart!";
        Time.timeScale = 0f;
    }

    public void AddInformation(FTA_CardBaseScript card)
    {
        string cardInfo = card.Info();
        _cardInfoText1.gameObject.SetActive(true);
        _cardInfoText1.text = cardInfo;
        if (card.GetHP() != -1)
        {
            Debug.Log(card.hpSlider.value);
            card.hpSlider.value = (float)card.GetHP();
        }
        _cardInfoText1.transform.position = new Vector3(card.transform.position.x, card.transform.position.y-1.35f, 0);

    }

    public void ResetInformationString()
    {
        _cardInfoText1.gameObject.SetActive(false);
    }
    
    public void SpawnDamageNumber(int damageAmount, Vector3 enemyWorldPosition)
    {
        // 1. Convert 2D world position to screen pixel position
        Vector3 screenPosition = Camera.main.WorldToScreenPoint(enemyWorldPosition);

        // 2. Instantiate directly inside the Screen Space Canvas
        DamagePopup popup = Instantiate(damagePopupPrefab, mainCanvas.transform);

        // 3. Position the UI element and start its fall

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            mainCanvas.transform as RectTransform,
            screenPosition,
            mainCanvas.worldCamera,
            out Vector2 localPoint
        );
        popup.GetComponent<RectTransform>().anchoredPosition = localPoint;
        
        popup.Setup(damageAmount);
    }

}
