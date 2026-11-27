using UnityEngine;
using System.IO;

public class screen : MonoBehaviour
{
    private Material tvMaterial;
    private WebCamTexture webcamTexture;
    private string path;
    private int captureCnt = 1;

    void Start()
    {
        tvMaterial = GetComponent<Renderer>().material;

        if (WebCamTexture.devices.Length == 0){return;}

        webcamTexture = new WebCamTexture(WebCamTexture.devices[0].name);
        Debug.Log(webcamTexture.deviceName);
        
        path = Path.Combine(Application.persistentDataPath, "CapturedImages");
        Directory.CreateDirectory(path);
        
        Debug.Log("Screenshot saving location: " + path);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            if (webcamTexture != null && !webcamTexture.isPlaying)
            {
                tvMaterial.mainTexture = webcamTexture;
                webcamTexture.Play();
            }
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            if (webcamTexture != null && webcamTexture.isPlaying)
            {
                webcamTexture.Pause();
            }
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            if (webcamTexture != null && webcamTexture.isPlaying && webcamTexture.didUpdateThisFrame)
            {
                Texture2D snapshot = new Texture2D(
                    webcamTexture.width,
                    webcamTexture.height
                );
		snapshot.SetPixels(webcamTexture.GetPixels());
                snapshot.Apply();

                byte[] imageBytes = snapshot.EncodeToPNG();

                string filePath = Path.Combine(
                    path,
                    captureCnt.ToString() + ".png"
                );

                File.WriteAllBytes(filePath, imageBytes);

                Destroy(snapshot);
                captureCnt++;
            }
        }
    }

    void OnDestroy()
    {
        if (webcamTexture != null)
        {
            webcamTexture.Stop();
        }
    }
}
