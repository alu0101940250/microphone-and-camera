using UnityEngine;

public class recordAudio : MonoBehaviour
{
    private AudioSource audioSource;
    private AudioClip audioClip;
    private string micName;
    private bool recording = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (Microphone.devices.Length == 0){return;}

        micName = Microphone.devices[0];

        audioClip = Microphone.Start(
            micName,
            true,
            10,
            44100
        );

        audioSource.clip = audioClip;
        recording = true;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)){
            if (recording && audioClip != null){
                audioSource.Play();
            }
        }

        if (Input.GetKeyDown(KeyCode.T)){
            if (recording){
                audioSource.Stop();
                Microphone.End(micName);

                recording = false;
            }
        }
    }
}
