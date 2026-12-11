using UnityEngine;

public class ChunkGeneration : MonoBehaviour, IDataPersistence
{
    PlayerController cont;
    public int height;
    public int width;
    [SerializeField] GameObject chunkPrefab;
    [SerializeField] GameObject chunkPrefabTwo;
    [SerializeField] GameObject chunkPrefabThree;
    [SerializeField] GameObject chunkPrefabFour;
    [SerializeField] GameObject chunkPrefabFive;
    [SerializeField] GameObject chunkPrefabSix;
    [SerializeField] int[] biomeTrans1; 
    public GameObject[,,] chunks;
    bool[,,] generatedChunks;
    int[,,] chunkData;
    [SerializeField] float renderDistance;
    [SerializeField] float noise;
    [SerializeField] float heightThreshold;
    [SerializeField] float chunkSize;
    public breakHolder holder;
    int seedValue;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        cont = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        cont.canMove = false;
        chunks = new GameObject[width, height, width];
        generatedChunks = new bool[width, height, width];
        chunkData = new int[width, height, width];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                for (int z = 0; z < width; z++)
                {
                    GameObject newChunk;
                    if(y <= biomeTrans1[0])
                    {
                        newChunk = Instantiate(chunkPrefab, new Vector3(transform.position.x + (x * chunkSize), transform.position.y - (y * chunkSize), transform.position.z + (z * chunkSize)), transform.rotation, transform);
                    }
                    else if (y <= biomeTrans1[1])
                    {
                        newChunk = Instantiate(chunkPrefabTwo, new Vector3(transform.position.x + (x * chunkSize), transform.position.y - (y * chunkSize), transform.position.z + (z * chunkSize)), transform.rotation, transform);
                    }
                    else if (y <= biomeTrans1[2])
                    {
                        newChunk = Instantiate(chunkPrefabThree, new Vector3(transform.position.x + (x * chunkSize), transform.position.y - (y * chunkSize), transform.position.z + (z * chunkSize)), transform.rotation, transform);
                    }
                    else if (y <= biomeTrans1[3])
                    {
                        newChunk = Instantiate(chunkPrefabFour, new Vector3(transform.position.x + (x * chunkSize), transform.position.y - (y * chunkSize), transform.position.z + (z * chunkSize)), transform.rotation, transform);
                    }
                    else if (y <= biomeTrans1[4])
                    {
                        newChunk = Instantiate(chunkPrefabFive, new Vector3(transform.position.x + (x * chunkSize), transform.position.y - (y * chunkSize), transform.position.z + (z * chunkSize)), transform.rotation, transform);
                    }
                    else
                    {
                        newChunk = Instantiate(chunkPrefabSix, new Vector3(transform.position.x + (x * chunkSize), transform.position.y - (y * chunkSize), transform.position.z + (z * chunkSize)), transform.rotation, transform);
                    }
                    chunks[x, y, z] = newChunk;
                    if (Vector3.Distance(newChunk.transform.position, cont.transform.position) > renderDistance)
                    {
                        generatedChunks[x, y, z] = false;
                        newChunk.SetActive(false);
                    }
                    else
                    {
                        generatedChunks[x, y, z] = true;
                        newChunk.GetComponent<DirtGeneration>().generateDirt(noise, heightThreshold);
                    }
                }
            }
        }
        cont.canMove = true;
    }
    public void LoadData(GameData data)
    {
        if (data == null || data.chunkArray == null)
            return;

        foreach (chunkData dat in data.chunkArray)
        {
            int x = dat.chunkPositionx;
            int y = dat.chunkPositiony;
            int z = dat.chunkPositionz;
            if (chunks[x, y, z] == null)
                continue;

            DirtGeneration dirt = chunks[x, y, z].GetComponent<DirtGeneration>();

            if (dirt == null)
                continue;
            if(data.seed != 0)
            {
                dirt.seed = data.seed;
            }
            else
            {
                dirt.seed = Random.Range(1, 9999);
            }
            seedValue = dirt.seed;
            dirt.chunkBreak = dat.chunkBreakData;
            dirt.breakBlocks();
        }

        
    }

    public void SaveData(ref GameData data)
    {
        /*Debug.Log("Chunks array null: " + (chunks == null));
        if (data == null || data.chunkArray == null)
            return;
        data.chunkArray.Clear();
        data.seed = seedValue;
        Debug.Log("Chunks array null2: " + (chunks == null));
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

                                data.chunkArray.Add(newData);
                            }
                        }
                    }
                    
                }
            }
        }*/
    }
    // Update is called once per frame
    void Update()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                for (int z = 0; z < width; z++)
                {
                    if (Vector3.Distance(chunks[x, y, z].transform.position, cont.transform.position) < renderDistance)
                    {
                        chunks[x, y, z].SetActive(true);
                        if (!generatedChunks[x, y, z])
                        {
                            chunks[x, y, z].GetComponent<DirtGeneration>().generateDirt(noise, heightThreshold);
                            generatedChunks[x, y, z] = true;
                        }
                    }
                    else
                    {
                        chunks[x, y, z].SetActive(false);
                    }

                }
            }
        }
    }
}
