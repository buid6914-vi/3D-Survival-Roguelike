using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;
    public List<WaveConfig> waves;
    public int currentWaveIndex;
    public float wavetimer=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if(Instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance=this;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        wavetimer += Time.deltaTime;
        if(wavetimer >= waves[currentWaveIndex].waveDuration)
        {
            currentWaveIndex++;
            wavetimer=0;

        }
    }
    public WaveConfig GetCurrentWave()
    {
        if (currentWaveIndex >= waves.Count) return null;
        return waves[currentWaveIndex];
    }
}
