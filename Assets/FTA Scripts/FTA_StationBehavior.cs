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
    private List<FTA_BerryBase> _BerryDrops;
    Vector3 myPosition;
        
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        _BerryDrops = new List<FTA_BerryBase>();
        produceAmount = 3;
        stationID = stationType.BerryBush;
        base.Start();
    }

    protected override void Update()
    {
        myPosition = new Vector3(transform.position.x, transform.position.y, transform.position.z);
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
        }
        else if (produceAmount <= 0) Destroy(this.GameObject());
    }

    protected void SpawnOccaBerry()
    {
        _berryDrop = new FTA_BerryBase(0);
        _BerryDrops.Add(Instantiate(_berryDrop, myPosition, Quaternion.identity));
    }

    protected void SpawnPashoBerry()
    {
        _berryDrop = new FTA_BerryBase(1);
        _BerryDrops.Add(Instantiate(_berryDrop, myPosition, Quaternion.identity));
    }

    protected void SpawnRindoBerry()
    {
        _berryDrop = new FTA_BerryBase(2);
        _BerryDrops.Add(Instantiate(_berryDrop, myPosition, Quaternion.identity));
    }

    protected void SpawnChilanBerry()
    {
        _berryDrop = new FTA_BerryBase(3);
        _BerryDrops.Add(Instantiate(_berryDrop, myPosition, Quaternion.identity));
    }
}
