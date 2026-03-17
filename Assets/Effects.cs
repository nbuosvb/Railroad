using UnityEngine;

public class Effects : MonoBehaviour
{
    public GameObject effect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    private void OnTriggerEnter(Collider other)
    {
        Instantiate(effect);
    }
}
