using UnityEngine;

public class Board : MonoBehaviour
{
    [Header("Tamaño del tablero")]
    [SerializeField] private int width = 6;
    [SerializeField] private int height = 6;

    [Header("Prefab de la celda")]
    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private float spacing = 1.1f; // Ajusta este valor en el Inspector
    void Awake()
    {
        
        
    }
    
    void Start()
    {
        Debug.Log($"Tablero creado con dimensiones: {width} x {height}");
        //for (int y = 0; y < height; y++)
        //{
        //    for (int x = 0; x < width; x++)
        //    {
        //        // Crear una instancia de la celda
        //        Instantiate(cellPrefab, new Vector3(x, y, 0), Quaternion.identity);
        //    }
        //}
   
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Vector3 position = new Vector3(x * spacing, y * spacing, 0);
                GameObject cell = Instantiate(cellPrefab, position, Quaternion.identity);

                // Opcional: hacer que las celdas sean hijas del tablero para mantener la jerarquía limpia
                cell.transform.SetParent(transform);
            }
        }
    
    }


    void Update()
    {
        
    }
}
