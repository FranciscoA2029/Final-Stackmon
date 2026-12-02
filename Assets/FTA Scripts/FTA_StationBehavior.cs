using System;
using System.Collections.Generic;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class FTA_StationBehavior : FTA_CardBaseScript
{
    public enum stationType { BerryBush}

    public stationType stationID;
    [SerializeField] int produceAmount;
    
    [SerializeField] FTA_BerryBase _berryDrop;

    
        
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
        if (produceAmount > 0)
        {
            int nextBerryProduced = Random.Range(1, 6);
            switch (interacterType)
            {
                case FTA_StackmonBase.StackType.Fire:
                    switch (nextBerryProduced)
                    {
                        case >= 1 and <= 3:
                            SpawnOccaBerry();
                            break;
                        case 4:
                            SpawnPashoBerry();
                            break;
                        case 5:
                            SpawnRindoBerry();
                            break;
                        case 6:
                            SpawnChilanBerry();
                            break;
                    }

                    break;

                case FTA_StackmonBase.StackType.Water:
                    switch (nextBerryProduced)
                    {
                        case 1:
                            SpawnOccaBerry();
                            break;
                        case >= 2 and <= 4:
                            SpawnPashoBerry();
                            break;
                        case 5:
                            SpawnRindoBerry();
                            break;
                        case 6:
                            SpawnChilanBerry();
                            break;
                    }

                    break;

                case FTA_StackmonBase.StackType.Grass:
                    switch (nextBerryProduced)
                    {
                        case 1:
                            SpawnOccaBerry();
                            break;
                        case 2:
                            SpawnPashoBerry();
                            break;
                        case >= 3 and <= 5:
                            SpawnRindoBerry();
                            break;
                        case 6:
                            SpawnChilanBerry();
                            break;
                    }

                    break;

                case FTA_StackmonBase.StackType.Normal:
                    switch (nextBerryProduced)
                    {
                        case 1:
                            SpawnOccaBerry();
                            break;
                        case 2:
                            SpawnPashoBerry();
                            break;
                        case 3:
                            SpawnRindoBerry();
                            break;
                        case >= 4 and <= 6:
                            SpawnChilanBerry();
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

    }

    protected void SpawnOccaBerry()
    {
        Vector3 randPos = new Vector3(Random.Range(transform.position.x-1, transform.position.x+1), 
                                      Random.Range(transform.position.y-1, transform.position.y+1), 0);
        FTA_BerryBase newBerry = Instantiate(_berryDrop, randPos, Quaternion.identity);
        newBerry.Initialize(0);
        _gameManager.AddCard(newBerry);
    }

    protected void SpawnPashoBerry()
    {
        Vector3 randPos = new Vector3(Random.Range(transform.position.x-1, transform.position.x+1), 
            Random.Range(transform.position.y-1, transform.position.y+1), 0);
        FTA_BerryBase newBerry = Instantiate(_berryDrop, randPos, Quaternion.identity);
        newBerry.Initialize(1);
        _gameManager.AddCard(newBerry);
    }

    protected void SpawnRindoBerry()
    {
        Vector3 randPos = new Vector3(Random.Range(transform.position.x-1, transform.position.x+1), 
            Random.Range(transform.position.y-1, transform.position.y+1), 0);
        FTA_BerryBase newBerry = Instantiate(_berryDrop, randPos, Quaternion.identity);
        newBerry.Initialize(2);
        _gameManager.AddCard(newBerry);
    }

    protected void SpawnChilanBerry()
    {
        Vector3 randPos = new Vector3(Random.Range(transform.position.x-1, transform.position.x+1), 
            Random.Range(transform.position.y-1, transform.position.y+1), 0);
        FTA_BerryBase newBerry = Instantiate(_berryDrop, randPos, Quaternion.identity);
        newBerry.Initialize(3);
        _gameManager.AddCard(newBerry);
    }
    
    public override string Info()
    {
        return "Class: BerryBush";
    }
}
