using UnityEngine;

public class CozyAudioManager : MonoBehaviour
{
    [Header("Источники звука")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource ambientSource;

    [Header("Клипы действий")]
    [SerializeField] private AudioClip bookPickupClip;
    [SerializeField] private AudioClip bookPlaceClip;
    [SerializeField] private AudioClip orderAcceptClip;
    [SerializeField] private AudioClip tubeDeliverClip;

    [Header("Фон поезда")]
    [SerializeField] private AudioClip trainAmbientClip;
    [SerializeField, Range(0f, 1f)] private float ambientVolume = 0.25f;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.7f;

    private void Awake()
    {
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }

        if (ambientSource == null)
        {
            ambientSource = gameObject.AddComponent<AudioSource>();
            ambientSource.playOnAwake = false;
            ambientSource.loop = true;
        }
    }

    private void Start()
    {
        PlayTrainAmbient();
    }

    public void PlayTrainAmbient()
    {
        if (ambientSource == null || trainAmbientClip == null) return;
        ambientSource.clip = trainAmbientClip;
        ambientSource.volume = ambientVolume;
        ambientSource.loop = true;
        if (!ambientSource.isPlaying)
        {
            ambientSource.Play();
        }
    }

    public void PlayBookPickup() => PlayOneShot(bookPickupClip, 0.92f, 1.05f);
    public void PlayBookPlace() => PlayOneShot(bookPlaceClip, 0.95f, 1.05f);
    public void PlayOrderAccept() => PlayOneShot(orderAcceptClip, 0.98f, 1.03f);
    public void PlayTubeDeliver() => PlayOneShot(tubeDeliverClip, 0.95f, 1.04f);

    private void PlayOneShot(AudioClip clip, float minPitch, float maxPitch)
    {
        if (sfxSource == null || clip == null) return;
        sfxSource.pitch = Random.Range(minPitch, maxPitch);
        sfxSource.PlayOneShot(clip, sfxVolume);
    }
}