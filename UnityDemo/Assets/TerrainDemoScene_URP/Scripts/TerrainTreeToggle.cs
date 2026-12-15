using UnityEngine;

public class TerrainTreeToggle : MonoBehaviour
{
    private void OnEnable()
    {
        var terrains = FindObjectsByType<Terrain>(
            FindObjectsInactive.Include
        );

        foreach (Terrain terrain in terrains)
        {
            terrain.drawTreesAndFoliage = false;
        }

        RenderSettings.fogDensity = 0.0001f;
    }

    private void OnDisable()
    {
        var terrains = FindObjectsByType<Terrain>(
            FindObjectsInactive.Include
        );

        foreach (Terrain terrain in terrains)
        {
            terrain.drawTreesAndFoliage = true;
        }

        RenderSettings.fogDensity = 0.0005f;
    }
}