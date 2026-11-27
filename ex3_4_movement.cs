using UnityEngine;

public class ex3_4_movement : MonoBehaviour
{
    public Transform shield;
    public Transform reference;
    private AudioSource audioSource;

    private void Awake(){
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable(){
        ex3_4_proximity.OnCubeClose += Response;
    }

    private void OnDisable(){
        ex3_4_proximity.OnCubeClose -= Response;
    }

    private void Response(){
        if (CompareTag("tipo1")){
            if (shield != null){
                transform.position = shield.position;

                if (audioSource != null){
                    audioSource.Play();
                }
            }
        }
        else if (CompareTag("tipo2")){
            if (reference != null){
                transform.LookAt(reference.position);
            }
        }
    }
}
