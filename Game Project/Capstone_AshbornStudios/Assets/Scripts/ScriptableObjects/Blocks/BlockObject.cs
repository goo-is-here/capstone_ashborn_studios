using UnityEngine;

[CreateAssetMenu(fileName = "BlockObject", menuName = "Scriptable Objects/BlockObject")]
public class BlockObject : ScriptableObject
{
    //block object variables
    public Material mat;
    public GameObject particles;
    public GameObject dropped;
    public float blockHealth;
    public float minDamage;
    //public blockType type; Had to dash this one out because the rest of the Types weren't showing up in the Block Object
    public ItemEnum type;
    public AudioClip breaking;
    public AudioClip broke;
}
