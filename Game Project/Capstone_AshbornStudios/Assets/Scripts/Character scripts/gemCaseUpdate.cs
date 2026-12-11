using UnityEngine;

public class gemCaseUpdate : MonoBehaviour
{
    public Animator anim;
    public float distance;
    GameObject cont;
    private void Start()
    {
        cont = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if(Vector3.Distance(cont.transform.position, transform.position) < distance)
        {
            anim.SetBool("PlayerNear", true);
        }
        else
        {
            anim.SetBool("PlayerNear", false);
        }
    }
}
