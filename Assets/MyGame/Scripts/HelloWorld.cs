using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      Debug.Log ("Hello World");
      Debug.Log("Hallo Zufall, gib mir einen Ort");
 
        string[] locations =
        {
            "Serverstadt",
            "digitales Archiv",
            "Pixelwald",
            "Computersystem eines Raumschiffs",
            "verlassenes Spiel",
            "unterirdisches Datennetz"
        };
 
        int randomLocation = Random.Range(0, locations.Length);
 
        Debug.Log("Wo: " + locations[randomLocation]);
        
    }
      


    

    // Update is called once per frame
    void Update()
    {
        
    }
}
