using UnityEngine;

public class ex3_4_proximity : MonoBehaviour
{
    public delegate void Proximity();
    public static event Proximity OnCubeClose;
    
    private void OnTriggerEnter(Collider collider){
    	if(collider.gameObject.CompareTag("Cube")){
    		OnCubeClose?.Invoke();
    	}
    }
}
