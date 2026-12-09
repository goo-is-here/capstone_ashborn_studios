using UnityEngine;

public class climbingTest : MonoBehaviour
{
    RaycastHit feetClimb;
    [HideInInspector]
    public bool climbing = false;

    [Header("Climbing Detection")]
    public float lengthOfClimb = 1f;

    [Header("Climbable Surface Layer")]
    public LayerMask diggable;

    //this method checks if there is some object in front of the player
    private void Update()
    {
        climbing = Physics.Raycast(
            transform.position,transform.forward,out feetClimb,lengthOfClimb, diggable, QueryTriggerInteraction.Ignore);
       
    }
    
};
