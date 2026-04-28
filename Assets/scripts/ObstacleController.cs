using UnityEngine;

public class ObstacleController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float posY=Random.Range(-5, 0);
        transform.position=new Vector3(15,posY,0);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.left*5f*Time.deltaTime);
        if(transform.position.x<-15) Destroy(this.gameObject);
    }
}
