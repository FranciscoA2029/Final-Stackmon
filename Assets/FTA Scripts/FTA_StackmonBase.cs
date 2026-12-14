using System.Collections;
using System.Diagnostics;
using Unity.VisualScripting;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;
using UnityEngine.InputSystem;

public class FTA_StackmonBase : FTA_CardBaseScript
{
    public enum StackType {
        Fire, Water, Grass, Normal
    }

    public enum NameType
    {
        Slugma, Magcargo, Escargeant,
        Spheal, Sealeo, Walrein,
        Sewaddle, Swadloon, Leavanny,
        Rattata, Raticate, RatiKing,
    }

    int levelUpMargin1 = 100;
    
    int nextStackmonType;
    StackType stackmonType;
    NameType stackmonName;
    [SerializeField] bool ally;
    
    //Sound Stuff
    public AudioSource audioSource;
    
    public AudioClip popSoundClip;
    public AudioClip evoSoundClip;

    [SerializeField] Sprite[] stackmonSprites;
    
    int hitPoints;
    int maxHitPoints;
    int attack;
    [SerializeField] int exp;
    [SerializeField] int stage = 0;

    [SerializeField] CardPack cardPack;

    
    protected override void Start()
    {
        base.Start();
        DetermineStackmonTypeID();
        DetermineStackmonStats();
        exp = 0;
        //If Hungry Feeding()
    }

    protected override void Update()
    {
        
        CheckExp(); // CHANGE INTO ONLY WHEN GAINING EXP
        base.Update();
    }

    protected virtual void DetermineStackmonTypeID()
    {
        nextStackmonType = Random.Range(0, 4);
        switch (nextStackmonType)
        {
            case 0:
                stackmonType = StackType.Fire;
                stackmonName = NameType.Slugma;
                GetComponent<SpriteRenderer>().sprite = stackmonSprites[0];
                break;
            case 1:
                stackmonType = StackType.Water;
                stackmonName = NameType.Spheal;
                GetComponent<SpriteRenderer>().sprite = stackmonSprites[3];
                break;
            case 2:
                stackmonType = StackType.Grass;
                stackmonName = NameType.Sewaddle;
                GetComponent<SpriteRenderer>().sprite = stackmonSprites[6];
                break;
            case 3:
                stackmonType = StackType.Normal;
                stackmonName = NameType.Rattata;
                GetComponent<SpriteRenderer>().sprite = stackmonSprites[9];
                break;
        }
    }


    protected virtual void DetermineStackmonStats()
    {
        // Enemies are just made weaker :p
        if (!ally)
        {
            hitPoints = 4;
            attack = 1;
            return;
        }
        
        // Upon being called, does all the stuff to change Stackmon's stats
        switch (stage)
        {
            case 0:
                hitPoints = Random.Range(4, 7);
                maxHitPoints = hitPoints;
                attack = Random.Range(2, 4);
                break;
            case 1:
                hitPoints = Random.Range(8, 14);
                maxHitPoints = hitPoints;
                attack = Random.Range(4, 6);
                switch (stackmonType)
                {
                    case StackType.Fire:
                        stackmonName = NameType.Magcargo;
                        GetComponent<SpriteRenderer>().sprite = stackmonSprites[1];
                        break;
                    case StackType.Water:
                        stackmonName = NameType.Sealeo;
                        GetComponent<SpriteRenderer>().sprite = stackmonSprites[4];
                        break;
                    case StackType.Grass:
                        stackmonName = NameType.Swadloon;
                        GetComponent<SpriteRenderer>().sprite = stackmonSprites[7];
                        break;
                    case StackType.Normal:
                        stackmonName = NameType.Raticate;
                        GetComponent<SpriteRenderer>().sprite = stackmonSprites[10];
                        break;
                }
                break;
            case 2:
                hitPoints = Random.Range(15, 23);
                maxHitPoints = hitPoints;
                attack = Random.Range(6, 9);
                switch (stackmonType)
                {
                    case StackType.Fire:
                        stackmonName = NameType.Escargeant;
                        GetComponent<SpriteRenderer>().sprite = stackmonSprites[2];
                        break;
                    case StackType.Water:
                        stackmonName = NameType.Walrein;
                        GetComponent<SpriteRenderer>().sprite = stackmonSprites[5];
                        break;
                    case StackType.Grass:
                        stackmonName = NameType.Leavanny;
                        GetComponent<SpriteRenderer>().sprite = stackmonSprites[8];
                        break;
                    case StackType.Normal:
                        stackmonName = NameType.RatiKing;
                        GetComponent<SpriteRenderer>().sprite = stackmonSprites[11];
                        break;
                }
                break;
            default:
                break;
        }
    }

    protected virtual void CheckExp()
    {
        if (exp >= levelUpMargin1 && stage == 0)
        {
            stage++;
            exp -= levelUpMargin1;
            DetermineStackmonStats();
            audioSource.generator = evoSoundClip;
            audioSource.PlayOneShot(evoSoundClip);
        }

        if (exp >= 3 * levelUpMargin1 && stage == 1)
        {
            stage++;
            exp -= 3 * levelUpMargin1;
            DetermineStackmonStats();
            audioSource.generator = evoSoundClip;
            audioSource.PlayOneShot(evoSoundClip);
        }

    }

    protected override void checkInteraction(FTA_CardBaseScript otherCard, bool drop)
    {
        if (this.ally)
        {
            switch (otherCard)
            {
                case FTA_StackmonBase stackmon:
                    if (stackmon.CheckAlly() && this.ally)
                    {
                        stackmon.GetComponent<SpriteRenderer>().color = Color.green;
                        //do ally stuff
                    }
                    else if (!stackmon.CheckAlly() && this.ally)
                    {
                        stackmon.GetComponent<SpriteRenderer>().color = Color.red;
                        if (drop)
                        {
                            Combat(stackmon);
                        }
                        //do enemy battle stuff
                    }
                    break;
                case FTA_StationBehavior station:
                    station.GetComponent<SpriteRenderer>().color = Color.green;
                    if (drop)
                    {
                        //Debug.Log("interacting");
                        StartCoroutine(WorkForBerry(station));
                    }

                    break;
            }
        }

    }

    public void Scaling(int round)
    {
        this.attack += (int)(round - 1) / 4;
        this.hitPoints += round - 1;
    }


    void Combat(FTA_StackmonBase enemy)
    {
        assumeCombatPosition(enemy);
        this.IsBusy();
        enemy.IsBusy();
        goTurn(enemy);
        
    }

    async void goTurn(FTA_StackmonBase enemy)
    {
        this.Attack(enemy);
        enemy.Attack(this);
        if (this.hitPoints <= 0)
        {
            enemy.IsBusy();
            audioSource.generator = popSoundClip;
            audioSource.PlayOneShot(popSoundClip);
            Destroy(this.gameObject);
            enemy.GetComponent<SpriteRenderer>().flipY = false;
            return;
        }else if (enemy.hitPoints <= 0)
        {
            this.IsBusy();
            audioSource.generator = popSoundClip;
            audioSource.PlayOneShot(popSoundClip);
            _gameManager.DeleteEnemies(enemy);
            enemy.DropItem();
            Destroy(enemy.gameObject);
            return;
        }
        //Debug.Log("Ally HP:  " + this.hitPoints + ", Enemy HP: " + enemy.hitPoints);
        //Debug.Log("Ally Attack" + this.attack + ", Enemy Attack: " + enemy.attack);
        await Awaitable.WaitForSecondsAsync(2f);
        goTurn(enemy);
    }

    void assumeCombatPosition(FTA_StackmonBase enemy)
    {
        float averagePosX = (this.transform.position.x +enemy.transform.position.x)/2;
        float averagePosY =(this.transform.position.y +enemy.transform.position.y)/2;
        enemy.GetComponent<SpriteRenderer>().flipY = true;
        this.transform.position = new Vector3(averagePosX, averagePosY - 1, 0);
        enemy.transform.position = new Vector3(averagePosX, averagePosY + 1, 0);
            
    }

    public void Feeding(int xp)
    {
        this.exp += xp;
        if (this.hitPoints < maxHitPoints)
        {
            hitPoints += 2;
        }
        // Debug.Log(this.exp);
    }

    public bool CheckAlly()
    {
        return ally;
    }

    public void Attack(FTA_StackmonBase enemy)
    {
        enemy.hitPoints -= this.attack * GetElementMultiplier(this.stackmonType, enemy.stackmonType);
        enemy._gameManager.SpawnDamageNumber(this.attack, enemy.transform.position);
    }

    private int GetElementMultiplier(StackType attackType, StackType defendType)
    {
        return (attackType, defendType) switch
        {   
            (StackType.Fire, StackType.Grass) => 2,
            (StackType.Water, StackType.Fire) => 2,
            (StackType.Grass, StackType.Water) => 2,

            _ => 1
        };
    }

    private void DropItem()
    {
        int dropProb = Random.Range(0, 101);
        if (dropProb > 55)
        {
            _gameManager.SpawnCardPack(this.transform.position.x, this.transform.position.y);
        }

    }

    IEnumerator WorkForBerry(FTA_StationBehavior berryStation)
    {
        while (berryStation.produceAmount > 0)
        {
            //Debug.Log("producing");
            yield return new WaitForSeconds(2f);
            berryStation.DoStationFunction(this.stackmonType);
        }

    }

    public override string Info()
    {
        if(ally)
        return stackmonName + "\nType: " + stackmonType + " \nHP: " + this.hitPoints + "\nATK: " + this.attack;
        return "Enemy " + stackmonName  + "\nType: " + stackmonType + " \nHP: " + this.hitPoints + "\nATK: " + this.attack;
    }

    public override float GetHP()
    {
        
        Debug.Log("hit points: " + hitPoints);
        Debug.Log("max hit points " + maxHitPoints);
        float remain = (float)hitPoints / (float)maxHitPoints;
        Debug.Log("percent: " + remain);
        return remain;
    }
    
}
