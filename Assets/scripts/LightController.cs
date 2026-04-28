using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightController : MonoBehaviour
{
    Light2D _light;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _light = this.GetComponent<Light2D>();
        //Debug.Log(_light.pointLightOuterRadius);
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(_light.pointLightOuterRadius);
        _light.pointLightOuterRadius -=Time.deltaTime; 
        if(_light.pointLightOuterRadius<=0) Destroy(this.gameObject);
    }
}
