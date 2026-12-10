using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class breakHolder : MonoBehaviour, IDataPersistence
{
    public GameObject[,,] chunks;
    public int height;
    public int width;
    public List<chunkData> saveArray;
    public ChunkGeneration chunk;
    public static breakHolder instance { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance != null)
        {
            Debug.Log("Manager here");
            Destroy(this.gameObject);
            return;
        }
        GameObject temp = GameObject.FindGameObjectWithTag("DirtGen");
        if(temp != null)
        {
            chunk = temp.GetComponent<ChunkGeneration>();
        }
        DontDestroyOnLoad(this.gameObject);
        chunks = new GameObject[width, height, width];
        if(chunk != null)
        {
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    for (int z = 0; z < width; z++)
                    {
                        chunks[x, y, z] = chunk.chunks[x, y, z];
                    }
                }
            }
        }
    }
    private void Update()
    {
        if(SceneManager.GetActiveScene().buildIndex == 2)
        {
            saveArray.Clear();
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    for (int z = 0; z < width; z++)
                    {
                        if (chunks[x, y, z] != null)
                        {
                            DirtGeneration dirt = chunks[x, y, z].GetComponent<DirtGeneration>();

                            if (dirt != null)
                            {
                                bool[] breakData = dirt.chunkBreak;
                                bool changed = false;
                                for (int i = 0; i < breakData.Length; i++)
                                {

                                    if (breakData[i])
                                    {
                                        changed = true;
                                    }
                                }
                                if (changed)
                                {
                                    chunkData newData = new chunkData(dirt.chunkBreak, x, y, z);
                                    saveArray.Add(newData);
                                }
                            }
                        }

                    }
                }
            }
        }
        
    }
    public void LoadData(GameData data)
    {
        return;
    }
    public void SaveData(ref GameData data)
    {
        if (data == null || data.chunkArray == null)
            return;
        data.chunkArray.Clear();
        foreach(chunkData chunk in saveArray)
        {
            data.chunkArray.Add(chunk);
        }
        
    }
}
