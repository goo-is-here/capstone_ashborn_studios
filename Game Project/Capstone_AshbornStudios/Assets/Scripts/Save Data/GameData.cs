using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class GameData
{
    public float damageVal;
    public float durability;
    public float maxDurability;
    public int scenceIndex;
    public Vector3 hubPosition;
    public Vector3 minePosition;
    public List<Item> inventory;
    public List<Vector3> minedBlocks;
    public List<string> treasureHolder;
    public int ruinsLocation;
    public bool droppedInventory;
    public List<Item> droppedContents;
    public Vector3 droppedPosition;
    public bool growRoomEntered;
    public Vector3[] gemPositions;
    public bool[] collectedGems;
    public float hungerValue;
    public List<GemPassive> equippedPassives;
    public int maxPassives;
    public bool lanternUnlocked;
    public List<chunkData> chunkArray;
    public int tool;
    public int objectNum;
    public int invent;
    public bool tutorial;
    public int clawIndex;
    public int seed;
    public bool[] spawnedFurniture;
    public Vector3[] spawnedFurniturePosition;
    public int[] spawnedFurnitureRotation;
    public int numFurniture = 5;
    public float distanceModifier = 1f;
    public int lantern;
    public int numSlots;
    public GameData()
    {
        this.treasureHolder = new List<string>();
        this.droppedContents = new List<Item>();
        this.inventory = new List<Item>();
        this.minedBlocks = new List<Vector3>();
        this.minePosition = new Vector3(0, 0, 0);
        this.hubPosition = new Vector3(0, 0, 0);
        this.droppedPosition = new Vector3(0, 0, 0);
        this.scenceIndex = 1;
        this.damageVal = 1;
        this.maxDurability = 500;
        this.durability = maxDurability;
        this.ruinsLocation = -1;
        this.droppedInventory = false;
        this.growRoomEntered = false;
        this.gemPositions = new Vector3[18];
        this.collectedGems = new bool[18];
        this.hungerValue = 100f;
        this.equippedPassives = new List<GemPassive>();
        this.lanternUnlocked = false;
        this.chunkArray = new List<chunkData>();
        this.tool = 0;
        this.objectNum = 0;
        this.invent = 0;
        this.lantern = 0;
        this.maxPassives = 1;
        this.tutorial = false;
        this.clawIndex = 0;
        this.seed = 0;
        this.spawnedFurniture = new bool[5];
        this.spawnedFurniturePosition = new Vector3[5];
        this.spawnedFurnitureRotation = new int[5];
        this.numSlots = 12;
    }
}
