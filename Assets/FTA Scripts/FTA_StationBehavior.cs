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

    }

    protected void SpawnBerryFromBush(int berryIdentity)
    {
        Vector3 randPos = new Vector3(Random.Range(transform.position.x-1, transform.position.x+1), 
            Random.Range(transform.position.y-1, transform.position.y+1), 0);
        FTA_BerryBase newBerry = Instantiate(_berryDrop, randPos, Quaternion.identity);
        newBerry.Initialize(berryIdentity);
        _gameManager.AddCard(newBerry);
    }
    
    public override string Info()
    {
        return "Class: BerryBush";
    }
}
