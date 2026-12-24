using UnityEngine;

public class DebugCrickets : MonoBehaviour
{
    [SerializeField] private GameObject asd;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(asd);
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("crickets");
        
    }
}
