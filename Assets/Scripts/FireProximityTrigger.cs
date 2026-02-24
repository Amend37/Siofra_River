using UnityEngine;

public class FireProximityTrigger : MonoBehaviour
{
    public ParticleSystem fire;
    public AudioSource igniteAudio;
    public AudioSource loopAudio;

    private bool isLit = false;

    private void Start()
    {
        fire.Stop();
        loopAudio.Stop();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isLit)
        {
            fire.Play();
            igniteAudio.Play();
            loopAudio.Play();
            isLit = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && isLit)
        {
            fire.Stop();
            loopAudio.Stop();
            isLit = false;
        }
    }
}