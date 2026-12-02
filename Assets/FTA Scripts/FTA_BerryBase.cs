using System.Collections;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEditor.VersionControl;
using UnityEngine;

public class FTA_BerryBase : FTA_CardBaseScript
{
    public enum BerryType {Occa, Pasho, Rindo, Chilan}
                        // Fire, Water, Grass, Normal

    int randomBerry;
    BerryType myID;
    int berryValue;
    bool hasAssigned = false;
    
    public FTA_BerryBase(int berryType)
    {
        myID = (BerryType)berryType;
        hasAssigned = true;
    }

    public FTA_BerryBase()
    {
        
    }
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        if (!hasAssigned)
        {
            DetermineBerryID();
        }
        DetermineBerryValue();
    }


    
    protected override void Update()
    {
        base.Update();
    }

    void DetermineBerryID()
    {
        randomBerry = Random.Range(0, 3);
        switch (randomBerry)
        {
            case 0:
                myID = BerryType.Occa;
                break;
            case 1:
                myID = BerryType.Pasho;
                break;
            case 2:
                myID = BerryType.Rindo;
                break;
            case 3:
                myID = BerryType.Chilan;
                break;
        }
        
    }

    void DetermineBerryValue()
    {
        berryValue = Random.Range(15, 25);
    }
    protected override void checkInteraction(FTA_CardBaseScript otherCard, bool drop)
    {
        switch (otherCard)
        {
            case FTA_StackmonBase stackmon:
            {
                if (stackmon.CheckAlly())
                {
                    stackmon.GetComponent<SpriteRenderer>().color = Color.green;
                    if (drop)
                    {
                        stackmon.Feeding(berryValue);
                        Destroy(this.gameObject);
                        _gameManager.DeleteCard(this);
                    }
                }

                break;
            }

        }
    }
    public override string Info()
    {
        return "Class: Berry \nType: " + myID + "\nXP: " +  berryValue;
    }
}
