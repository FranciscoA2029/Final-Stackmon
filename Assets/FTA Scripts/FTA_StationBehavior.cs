using System;
using System.Collections.Generic;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;
using UnityEngine.UI;

public class FTA_StationBehavior : FTA_CardBaseScript
{
    public enum stationType { BerryBush}

    public stationType stationID;
    [SerializeField] public int produceAmount;
    
    [SerializeField] FTA_BerryBase _berryDrop;

    [SerializeField] Slider timeSlider;
    
        
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        produceAmount = 3;
        stationID = stationType.BerryBush;
        base.Start();
    }

    protected override void Update()
    {
        base.Update();
        
    }
    
    public void DoStationFunction(FTA_StackmonBase.StackType interacterType)
    {
        
        int nextBerryProduced = Random.Range(1, 7);
        switch (interacterType)
        {
            case FTA_StackmonBase.StackType.Fire:
                switch (nextBerryProduced)
                {
                    case >= 1 and <= 3:
                        SpawnBerryFromBush(0);
                        break;
                    case 4:
                        SpawnBerryFromBush(1);
                        break;
                    case 5:
                        SpawnBerryFromBush(2);
                        break;
                    case 6:
                        SpawnBerryFromBush(3);
                        break;
                }

                break;

            case FTA_StackmonBase.StackType.Water:
                switch (nextBerryProduced)
                {
                    case 1:
                        SpawnBerryFromBush(0);
                        break;
                    case >= 2 and <= 4:
                        SpawnBerryFromBush(1);
                        break;
                    case 5:
                        SpawnBerryFromBush(2);
                        break;
                    case 6:
                        SpawnBerryFromBush(3);
                        break;
                }

                break;

            case FTA_StackmonBase.StackType.Grass:
                switch (nextBerryProduced)
                {
                    case 1:
                        SpawnBerryFromBush(0);
                        break;
                    case 2:
                        SpawnBerryFromBush(1);
                        break;
                    case >= 3 and <= 5:
                        SpawnBerryFromBush(2);
                        break;
                    case 6:
                        SpawnBerryFromBush(3);
                        break;
                }

                break;

            case FTA_StackmonBase.StackType.Normal:
                switch (nextBerryProduced)
                {
                    case 1:
                        SpawnBerryFromBush(0);
                        break;
                    case 2:
                        SpawnBerryFromBush(1);
                        break;
                    case 3:
                        SpawnBerryFromBush(2);
                        break;
                    case >= 4 and <= 6:
                        SpawnBerryFromBush(3);
                        break;
                }

                break;

        }

        produceAmount--;
        if(produceAmount <= 0)
        {
            _gameManager.DeleteCard(this);
            Destroy(this.GameObject());
        }

    }

    protected void SpawnBerryFromBush(int berryIdentity)
    {
        float minRadius = 1.0f;
        float maxRadius = 1.5f;

        // Pick a random direction (0 to 360 degrees in radians)
        float angle = Random.Range(0f, Mathf.PI * 2f);
        // Pick a random distance outside the bush
        float distance = Random.Range(minRadius, maxRadius);

        Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * distance;
        Vector3 randPos = transform.position + offset;

        FTA_BerryBase newBerry = Instantiate(_berryDrop, randPos, Quaternion.identity);
        newBerry.Initialize(berryIdentity);
        _gameManager.AddCard(newBerry);
    }

    //lerp the slider fill value 
    //need to better tie this to the coroutine in StackmonBase
    //ethan's suggestion: start a timer in StackmonBase
    //that runs here
    public void IncSlider()
    {
        timeSlider.value = Mathf.Lerp(1, 0, 0.1f * Time.deltaTime);
    }
    

    public override string Info()
    {
        return "Class: BerryBush";
    }
}
