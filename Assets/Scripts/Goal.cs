using UnityEngine;

public class Goal : MonoBehaviour
{
    [SerializeField] private ParticleSystem confettiParticle;
    [SerializeField] private string ballTag = "Ball";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(ballTag)) return;
        PlayConfetti();
    }

    private void PlayConfetti()
    {
        if (confettiParticle == null) return;
        confettiParticle.Stop(true);
        confettiParticle.Play();
    }
}
