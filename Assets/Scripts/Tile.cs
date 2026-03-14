using UnityEngine;

public class Tile : MonoBehaviour
{
    public Material dirtyMaterial;
    public Material cleanMaterial;

    public bool IsClean = false;

    private Renderer TileRenderer;    

    private void Awake()
    {
        TileRenderer = GetComponent<Renderer>(); 
    }

    private void Start()
    {
        SetDirty();
    }

    public void SetClean()
    {
        IsClean = true;
        TileRenderer.material = cleanMaterial;
        gameObject.tag = "CleanTile";
    }
    public void SetDirty()
    {
        IsClean = false;
        TileRenderer.material = dirtyMaterial;
        gameObject.tag = "DirtyTile";
    }    
}