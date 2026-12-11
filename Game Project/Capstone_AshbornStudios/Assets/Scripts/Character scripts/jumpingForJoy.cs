using UnityEngine;

public class jumpingForJoy : MonoBehaviour
{
    public AudioClip jump;
    public AudioClip land;

    public AudioSource source;

    void PlayJump()
    {
        source.PlayOneShot(jump);
    }
    void PlayLand()
    {
        source.PlayOneShot(land);
    }
}
